using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SchoolManagement.Api.Extensions;
using SchoolManagement.Application.ApplicationServices.IServices;
using SchoolManagement.Application.ApplicationServices.Maps_Dto;
using SchoolManagement.Application.ApplicationServices.Maps_Dto.Identity;
using SchoolManagement.Domain.Common;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("identity")]
public class IdentityController : ControllerBase
{
    private readonly IIdentityService _service;
    private readonly ISuperAdminService _superAdmin;

    public IdentityController(IIdentityService service, ISuperAdminService superAdmin)
    {
        _service = service;
        _superAdmin = superAdmin;
    }

    [HttpPost("register")]
    [Authorize(Roles = Roles.SuperAdmin)]
    public IActionResult Register([FromBody] RegisterDto dto)
        => BadRequest(new { message = "Crea las cuentas desde el módulo correspondiente para vincularlas a su perfil e institución." });

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
    {
        var (success, token, role, userName, isDean, institutionId, theme) =
            await _service.CheckCredentialsAsync(dto, ct);

        if (!success)
            return Unauthorized(new { message = "Credenciales incorrectas." });

        return Ok(new
        {
            token,
            role,
            userName,
            isDean,
            institutionId,
            theme
        });
    }

    [HttpGet("list")]
    [Authorize(Roles = Roles.SuperAdmin)]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var users = await _service.ListUsersAsync(ct);
        return Ok(users.Select(u => new { u.Id, u.UserName, u.Email }));
    }

    [HttpPut("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromQuery] string userName, [FromBody] ChangePasswordDto dto, CancellationToken ct)
    {
        if (!string.Equals(User.Identity?.Name, userName, StringComparison.OrdinalIgnoreCase)) return Forbid();
        var result = await _service.ChangePasswordAsync(userName, dto, ct);
        return this.ToActionResult(result);
    }

    [HttpDelete("delete/{userId}")]
    [Authorize(Roles = Roles.SuperAdmin)]
    public async Task<IActionResult> DeleteUser(string userId, CancellationToken ct)
        => this.ToActionResult(await _superAdmin.DeleteUserAsync(userId, ct));

    [HttpDelete("me")]
    [Authorize]
    public IActionResult DeleteMyAccount([FromQuery] string userName)
        {
        if (!string.Equals(User.Identity?.Name, userName, StringComparison.OrdinalIgnoreCase)) return Forbid();
        return Conflict(new { message = "Solicita la baja a tu institución para conservar el historial escolar y gestionar la privacidad de tus datos." });
    }
}