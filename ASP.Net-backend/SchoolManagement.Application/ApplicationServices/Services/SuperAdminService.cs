using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.ApplicationServices.IServices;
using SchoolManagement.Application.ApplicationServices.Maps_Dto.Institution;
using SchoolManagement.Application.ApplicationServices.Maps_Dto.SuperAdmin;
using SchoolManagement.Application.Common;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Common;
using SchoolManagement.Infrastructure;
using SchoolManagement.Infrastructure.Common.GenericInterface;
using SchoolManagement.Infrastructure.Identity;

namespace SchoolManagement.Application.ApplicationServices.Services;

public class SuperAdminService : ISuperAdminService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdentityManager _identityManager;
    private readonly Context _context;

    private static bool Active(User user) => !(user.LockoutEnabled && user.LockoutEnd > DateTimeOffset.UtcNow);

    public SuperAdminService(
        IUnitOfWork unitOfWork,
        IIdentityManager identityManager,
        Context context)
    {
        _unitOfWork = unitOfWork;
        _identityManager = identityManager;
        _context = context;
    }

    public async Task<Result<SuperAdminDashboardDto>> GetDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        var institutions = await _unitOfWork.Repository<Institution>().Query()
            .OrderBy(i => i.Name)
            .ToListAsync(cancellationToken);

        var totalUsers = _identityManager.ListUsers().Count;

        var institutionDtos = new List<InstitutionDto>();
        foreach (var inst in institutions)
        {
            var usersCount = await CountUsersInInstitutionAsync(inst.IdInstitution, cancellationToken);
            institutionDtos.Add(new InstitutionDto
            {
                IdInstitution = inst.IdInstitution,
                Name = inst.Name,
                Domain = inst.Domain,
                Email = inst.Email,
                Phone = inst.Phone,
                Plan = (int)inst.Plan,
                Status = (int)inst.Status,
                CreatedAt = inst.CreatedAt,
                UsersCount = usersCount
            });
        }

        return Result.Success(new SuperAdminDashboardDto
        {
            TotalInstitutions = institutions.Count,
            TotalUsers = totalUsers,
            Uptime = "Sin medición",
            Institutions = institutionDtos
        });
    }

    // ---------- Usuarios globales ----------

    public async Task<Result<IReadOnlyList<UserGlobalDto>>> ListUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var users = _identityManager.ListUsers();
        var result = new List<UserGlobalDto>();

        var institutions = await _unitOfWork.Repository<Institution>().Query()
            .ToListAsync(cancellationToken);
        var instById = institutions.ToDictionary(i => i.IdInstitution, i => i.Name);

        foreach (var user in users)
        {
            var roles = await _identityManager.GetRolesAsync(user.Id);
            var role = roles.FirstOrDefault() ?? "";

            int? institutionId = await ResolveInstitutionIdAsync(user.Id, role, cancellationToken);

            result.Add(new UserGlobalDto
            {
                Id = user.Id,
                UserName = user.UserName ?? "",
                Email = user.Email ?? "",
                Role = role,
                InstitutionId = institutionId,
                InstitutionName = institutionId.HasValue && instById.ContainsKey(institutionId.Value)
                    ? instById[institutionId.Value]
                    : "",
                IsActive = Active(user)
            });
        }

        return Result.Success<IReadOnlyList<UserGlobalDto>>(result);
    }

    public async Task<Result<UserGlobalDto>> CreateUserAsync(
        CreateUserGlobalDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password) ||
            dto.Password.Length < 12 || dto.UserName.Trim().Length > 80)
            return Result.Failure<UserGlobalDto>(Error.Validation("Usuario requerido (máximo 80 caracteres) y contraseña de al menos 12 caracteres."));
        var allowed = new[] { Roles.Director, Roles.Secretary, Roles.Maintenance, Roles.YearHead };
        if (!allowed.Contains(dto.Role))
            return Result.Failure<UserGlobalDto>(Error.Validation("Crea profesores, estudiantes y familiares desde sus módulos. Los administradores globales se crean mediante bootstrap."));
        if (!dto.InstitutionId.HasValue || !await _context.Institutions.AnyAsync(i => i.IdInstitution == dto.InstitutionId.Value && !i.IsDeleted && i.Status == InstitutionStatus.Active, cancellationToken))
            return Result.Failure<UserGlobalDto>(Error.Validation("Selecciona una institución activa."));
        if (!string.IsNullOrWhiteSpace(dto.Email) && !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(dto.Email))
            return Result.Failure<UserGlobalDto>(Error.Validation("Correo no válido."));

        await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
        var (ok, user, errors) = await _identityManager.CreateUserAsync(new User
        {
            UserName = dto.UserName.Trim(),
            Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
            LockoutEnabled = true
        }, dto.Password);
        if (!ok || user is null)
            return Result.Failure<UserGlobalDto>(Error.Validation(string.Join(", ", errors)));
        var (roleOk, roleErrors) = await _identityManager.AddRoleAsync(user.Id, dto.Role);
        if (!roleOk)
            return Result.Failure<UserGlobalDto>(Error.Validation(string.Join(", ", roleErrors)));
        await AssignProfileAsync(user, dto.Role, dto.InstitutionId, cancellationToken);
        await tx.CommitAsync(cancellationToken);
        return await GetUserByIdAsync(user.Id, cancellationToken);
    }

    public async Task<Result<UserGlobalDto>> UpdateUserAsync(
        string userId, UpdateUserGlobalDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null) return Result.NotFound<UserGlobalDto>("User", userId);
        var roles = await _identityManager.GetRolesAsync(user.Id);
        if (roles.Contains(Roles.SuperAdmin))
            return Result.Failure<UserGlobalDto>(Error.Validation("No se modifica una cuenta global desde este módulo."));
        var currentRole = roles.FirstOrDefault() ?? "";
        var currentInstitution = await ResolveInstitutionIdAsync(user.Id, currentRole, cancellationToken);
        if ((!string.IsNullOrWhiteSpace(dto.Role) && dto.Role != currentRole) ||
            (dto.InstitutionId.HasValue && dto.InstitutionId != currentInstitution))
            return Result.Failure<UserGlobalDto>(Error.Validation("El rol y la institución no se pueden cambiar aquí."));
        if (!string.IsNullOrWhiteSpace(dto.Email) && !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(dto.Email))
            return Result.Failure<UserGlobalDto>(Error.Validation("Correo no válido."));
        user.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        user.EmailConfirmed = false;
        var (ok, errors) = await _identityManager.UpdateUserAsync(user);
        if (!ok) return Result.Failure<UserGlobalDto>(Error.Validation(string.Join(", ", errors)));
        return await GetUserByIdAsync(user.Id, cancellationToken);
    }

    public async Task<Result> SetActiveAsync(string userId, bool active, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null) return Result.Failure(Error.NotFound("User", userId));
        if (await _identityManager.IsInRoleAsync(user.Id, Roles.SuperAdmin))
            return Result.Failure(Error.Validation("No se suspende una cuenta de administración global desde este módulo."));
        user.LockoutEnabled = true;
        user.LockoutEnd = active ? null : new DateTimeOffset(2099, 12, 31, 0, 0, 0, TimeSpan.Zero);
        user.AccessFailedCount = 0;
        // Cambia la marca de seguridad para invalidar los JWT ya emitidos.
        user.SecurityStamp = Guid.NewGuid().ToString("N");
        var (ok, errors) = await _identityManager.UpdateUserAsync(user);
        return ok ? Result.Success() : Result.Failure(Error.Validation(string.Join(", ", errors)));
    }

    public Task<Result> DeleteUserAsync(string userId, CancellationToken cancellationToken = default)
        => SetActiveAsync(userId, false, cancellationToken);

    // ---------- Helpers ----------

    private async Task<Result<UserGlobalDto>> GetUserByIdAsync(
        string userId, CancellationToken cancellationToken)
    {
        var user = _identityManager.ListUsers().FirstOrDefault(u => u.Id == userId);
        if (user is null) return Result.NotFound<UserGlobalDto>("User", userId);

        var roles = await _identityManager.GetRolesAsync(user.Id);
        var role = roles.FirstOrDefault() ?? "";
        var institutionId = await ResolveInstitutionIdAsync(user.Id, role, cancellationToken);

        var instName = "";
        if (institutionId.HasValue)
        {
            var inst = await _unitOfWork.Repository<Institution>()
                .GetByIdAsync(institutionId.Value, cancellationToken);
            instName = inst?.Name ?? "";
        }

        return Result.Success(new UserGlobalDto
        {
            Id = user.Id,
            UserName = user.UserName ?? "",
            Email = user.Email ?? "",
            Role = role,
            InstitutionId = institutionId,
            InstitutionName = instName,
            IsActive = Active(user)
        });
    }

    private async Task<int?> ResolveInstitutionIdAsync(
        string userId, string role, CancellationToken cancellationToken)
    {
        switch (role)
        {
            case "Director":
                var admin = await _unitOfWork.Repository<Administrator>().Query()
                    .FirstOrDefaultAsync(a => a.UserId == userId, cancellationToken);
                return admin?.IdInstitution;
            case "Secretary":
                var sec = await _unitOfWork.Repository<Secretary>().Query()
                    .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);
                return sec?.IdInstitution;
            case "Professor":
                var prof = await _unitOfWork.Repository<Professor>().Query()
                    .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
                return prof?.IdInstitution;
            case "Student":
                var stud = await _unitOfWork.Repository<Student>().Query()
                    .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);
                return stud?.IdInstitution;
            case "Maintenance":
                var maint = await _unitOfWork.Repository<MaintenanceWorker>().Query()
                    .FirstOrDefaultAsync(m => m.UserId == userId, cancellationToken);
                return maint?.IdInstitution;
            case "Family":
                var linked = await _context.FamilyLinks.Where(l => l.FamilyUserId == userId).Select(l => l.IdInstitution).Distinct().Take(2).ToListAsync(cancellationToken);
                return linked.Count == 1 ? linked[0] : null;
            case "YearHead":
                var yh = await _unitOfWork.Repository<YearHead>().Query()
                    .FirstOrDefaultAsync(y => y.UserId == userId, cancellationToken);
                return yh?.IdInstitution;
            default:
                return null; // SuperAdmin
        }
    }

    private async Task AssignProfileAsync(
        User user, string role, int? institutionId, CancellationToken cancellationToken)
    {
        var instId = institutionId ?? throw new InvalidOperationException("Falta institución.");

        switch (role)
        {
            case "Director":
                await _unitOfWork.Repository<Administrator>().AddAsync(new Administrator
                {
                    UserId = user.Id,
                    AdminName = user.UserName ?? "Director",
                    AdminSalary = 0,
                    IdInstitution = instId
                }, cancellationToken);
                break;
            case "Secretary":
                await _unitOfWork.Repository<Secretary>().AddAsync(new Secretary
                {
                    UserId = user.Id,
                    NameS = user.UserName ?? "Secretary",
                    SalaryS = 0,
                    IdInstitution = instId
                }, cancellationToken);
                break;
            case "Maintenance":
                await _unitOfWork.Repository<MaintenanceWorker>().AddAsync(new MaintenanceWorker
                {
                    UserId = user.Id,
                    NameMaint = user.UserName ?? "Maintenance",
                    SalaryMaint = 0,
                    IdInstitution = instId
                }, cancellationToken);
                break;
            case "YearHead":
                await _unitOfWork.Repository<YearHead>().AddAsync(new YearHead
                {
                    UserId = user.Id,
                    NameYearHead = user.UserName ?? "YearHead",
                    IdInstitution = instId
                }, cancellationToken);
                break;
            // Professor y Student se crean por sus propios endpoints
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<int> CountUsersInInstitutionAsync(
        int institutionId, CancellationToken cancellationToken)
    {
        var admins = await _unitOfWork.Repository<Administrator>().Query()
            .CountAsync(a => a.IdInstitution == institutionId, cancellationToken);
        var secs = await _unitOfWork.Repository<Secretary>().Query()
            .CountAsync(s => s.IdInstitution == institutionId, cancellationToken);
        var profs = await _unitOfWork.Repository<Professor>().Query()
            .CountAsync(p => p.IdInstitution == institutionId, cancellationToken);
        var studs = await _unitOfWork.Repository<Student>().Query()
            .CountAsync(s => s.IdInstitution == institutionId, cancellationToken);
        var maints = await _unitOfWork.Repository<MaintenanceWorker>().Query()
            .CountAsync(m => m.IdInstitution == institutionId, cancellationToken);
        var yhs = await _unitOfWork.Repository<YearHead>().Query()
            .CountAsync(y => y.IdInstitution == institutionId, cancellationToken);

        return admins + secs + profs + studs + maints + yhs;
    }
}