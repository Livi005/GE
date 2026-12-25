using System.Threading.RateLimiting;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Common;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SchoolManagement.Api.Middleware;
using SchoolManagement.Application;
using SchoolManagement.Application.Authentication;
using SchoolManagement.Infrastructure;
using SchoolManagement.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

// ---------- Controllers + ProblemDetails ----------
builder.Services.AddControllers(options =>
{
    options.Filters.Add<SchoolManagement.Api.Middleware.AuditLogFilter>();
});
builder.Services.AddScoped<SchoolManagement.Api.Middleware.AuditLogFilter>();
builder.Services.AddProblemDetails();

// ---------- Capas ----------
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

// ---------- Identity ----------
builder.Services.AddIdentityCore<User>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<Context>()
.AddDefaultTokenProviders();

// ---------- JWT ----------
var jwtSection = builder.Configuration.GetSection(JwtSettings.SectionName);
var jwtSettings = jwtSection.Get<JwtSettings>()
    ?? throw new InvalidOperationException("Falta la sección JwtSettings en appsettings.json.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
            ClockSkew = TimeSpan.Zero
        };
    });

if (Encoding.UTF8.GetByteCount(jwtSettings.Secret ?? "") < 32)
    throw new InvalidOperationException("Configure JwtSettings__Secret (32 bytes como mínimo).");
if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("DefaultConnection")))
    throw new InvalidOperationException("Configure ConnectionStrings__DefaultConnection.");
builder.Services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 15, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});

// ---------- Swagger ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SchoolManagement API",
        Version = "v1",
        Description = "Gestión escolar: notas, asistencia, personal y recursos."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Introduce 'Bearer {token}' sin comillas. El token se obtiene en /identity/login.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ---------- CORS ----------
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:4173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ---------- Exception Handling Middleware ----------
builder.Services.AddScoped<ExceptionHandlingMiddleware>();

var app = builder.Build();

// ---------- Pipeline ----------
app.UseExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/swagger/v1/swagger.json", "SchoolManagement API v1"));
}

if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup") || args.Contains("--migrate"))
{
    using var scope = app.Services.CreateScope();
    var initializer = scope.ServiceProvider.GetRequiredService<ContextInitializer>();
    await initializer.InitializeAsync();
    await initializer.SeedRolesAsync();
}
if (args.Contains("--bootstrap"))
{
    using var scope = app.Services.CreateScope();
    var initializer = scope.ServiceProvider.GetRequiredService<ContextInitializer>();
    await initializer.SeedRolesAsync();
    var username = app.Configuration["Bootstrap:AdminUser"] ?? throw new InvalidOperationException("Falta Bootstrap__AdminUser");
    var password = app.Configuration["Bootstrap:AdminPassword"] ?? throw new InvalidOperationException("Falta Bootstrap__AdminPassword");
    var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    if (await users.FindByNameAsync(username) is not null) throw new InvalidOperationException("El usuario ya existe.");
    var user = new User { UserName = username };
    var created = await users.CreateAsync(user, password);
    if (!created.Succeeded) throw new InvalidOperationException("No se pudo crear el administrador.");
    var role = await users.AddToRoleAsync(user, Roles.SuperAdmin);
    if (!role.Succeeded) { await users.DeleteAsync(user); throw new InvalidOperationException("No se pudo asignar el rol."); }
}
if (args.Contains("--migrate") || args.Contains("--bootstrap")) return;
if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Demo:Enabled"))
    await app.InitializeDatabaseAsync();
app.UseRouting();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.Use(async (ctx, next) =>
{
    if (ctx.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() is null && ctx.User.Identity?.IsAuthenticated == true)
    {
        var manager = ctx.RequestServices.GetRequiredService<UserManager<User>>();
        var userId = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = string.IsNullOrEmpty(userId) ? null : await manager.FindByIdAsync(userId);
        var claimedRole = ctx.User.FindFirstValue(ClaimTypes.Role) ?? ctx.User.FindFirstValue("role");
        if (user is null || await manager.IsLockedOutAsync(user) ||
            string.IsNullOrEmpty(claimedRole) || !await manager.IsInRoleAsync(user, claimedRole) ||
            ctx.User.FindFirstValue("securityStamp") != Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(user.SecurityStamp ?? string.Empty))))
        { ctx.Response.StatusCode = 401; return; }
    }
    if (ctx.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() is null && ctx.User.Identity?.IsAuthenticated == true && !ctx.User.IsInRole(Roles.SuperAdmin))
    {
        var db = ctx.RequestServices.GetRequiredService<Context>();
        if (db.CurrentTenantId is not int id || !await db.Institutions.AnyAsync(i => i.IdInstitution == id && !i.IsDeleted && i.Status == InstitutionStatus.Active))
        { ctx.Response.StatusCode = 403; return; }
        if (ctx.User.IsInRole(Roles.Family) &&
            !(ctx.Request.Path.Equals("/api/academic/family", StringComparison.OrdinalIgnoreCase) && HttpMethods.IsGet(ctx.Request.Method)) &&
            !ctx.Request.Path.Equals("/identity/change-password", StringComparison.OrdinalIgnoreCase) &&
            !ctx.Request.Path.StartsWithSegments("/api/user/preferences", StringComparison.OrdinalIgnoreCase))
        { ctx.Response.StatusCode = 403; return; }
    }
    await next();
});
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", async (Context db) =>
    await db.Database.CanConnectAsync() ? Results.Ok(new { status = "healthy" }) : Results.StatusCode(503)).AllowAnonymous();

app.Run();