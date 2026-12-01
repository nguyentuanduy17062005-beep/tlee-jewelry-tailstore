using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tailstore.API.DTOs;
using Tailstore.API.Models;
using Tailstore.API.Services;

namespace Tailstore.API.Controllers;

/// <summary>
/// Controller xử lý các nghiệp vụ xác thực (Đăng ký, Đăng nhập, Profile, Đổi mật khẩu)
/// và quản lý phân quyền (Admin).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    // ─────────────────────────────────────────────
    // POST /api/auth/register
    // ─────────────────────────────────────────────
    /// <summary>
    /// Đăng ký tài khoản người dùng mới.
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequestFromModelState("Dữ liệu đăng ký không hợp lệ.");

        var result = await _authService.RegisterAsync(dto);

        if (!result.Success)
        {
            return Conflict(result);
        }

        return Ok(result);
    }

    // ─────────────────────────────────────────────
    // POST /api/auth/login
    // ─────────────────────────────────────────────
    /// <summary>
    /// Đăng nhập hệ thống và nhận JWT Access Token.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequestFromModelState("Dữ liệu đăng nhập không hợp lệ.");

        var result = await _authService.LoginAsync(dto);

        if (!result.Success)
        {
            return Unauthorized(result);
        }

        return Ok(result);
    }

    // ─────────────────────────────────────────────
    // GET /api/auth/me (Yêu cầu JWT Bearer Token)
    // ─────────────────────────────────────────────
    /// <summary>
    /// Lấy thông tin tài khoản hiện tại của phiên đăng nhập.
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized(new AuthResponseDto
            {
                Success = false,
                Message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn."
            });
        }

        var result = await _authService.GetUserProfileAsync(userId.Value);
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    // ─────────────────────────────────────────────
    // POST /api/auth/refresh (Yêu cầu JWT Bearer Token)
    // ─────────────────────────────────────────────
    /// <summary>
    /// Làm mới JWT Access Token cho người dùng đang đăng nhập.
    /// </summary>
    [Authorize]
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken()
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized(new AuthResponseDto
            {
                Success = false,
                Message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn."
            });
        }

        var result = await _authService.RefreshTokenAsync(userId.Value);
        if (!result.Success)
        {
            return Unauthorized(result);
        }

        return Ok(result);
    }

    // ─────────────────────────────────────────────
    // PUT /api/auth/profile (Yêu cầu JWT Bearer Token)
    // ─────────────────────────────────────────────
    /// <summary>
    /// Cập nhật thông tin cá nhân (Họ tên, SĐT).
    /// </summary>
    [Authorize]
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequestFromModelState("Dữ liệu không hợp lệ.");

        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized(new AuthResponseDto
            {
                Success = false,
                Message = "Bạn cần đăng nhập để thực hiện thao tác này."
            });
        }

        var result = await _authService.UpdateProfileAsync(userId.Value, dto);
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    // ─────────────────────────────────────────────
    // POST /api/auth/change-password (Yêu cầu JWT Bearer Token)
    // ─────────────────────────────────────────────
    /// <summary>
    /// Thay đổi mật khẩu người dùng.
    /// </summary>
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequestFromModelState("Dữ liệu không hợp lệ.");

        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized(new AuthResponseDto
            {
                Success = false,
                Message = "Bạn cần đăng nhập để đổi mật khẩu."
            });
        }

        var result = await _authService.ChangePasswordAsync(userId.Value, dto);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    // ─────────────────────────────────────────────
    // POST /api/auth/assign-role (Yêu cầu quyền Admin)
    // ─────────────────────────────────────────────
    /// <summary>
    /// Phân quyền người dùng (Chỉ quản trị viên Admin mới có quyền thực hiện).
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost("assign-role")]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequestFromModelState("Dữ liệu không hợp lệ.");

        return await ExecuteAssignRoleAsync(dto.UserId, dto.Role);
    }

    // ─────────────────────────────────────────────
    // PUT /api/auth/users/{id}/role (Yêu cầu quyền Admin)
    // ─────────────────────────────────────────────
    /// <summary>
    /// Phân quyền người dùng theo ID trên route (Chỉ Admin).
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("users/{id:int}/role")]
    public async Task<IActionResult> UpdateUserRole(int id, [FromBody] UpdateRoleRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequestFromModelState("Dữ liệu không hợp lệ.");

        return await ExecuteAssignRoleAsync(id, dto.Role);
    }

    // ─────────────────────────────────────────────
    // GET /api/auth/users (Yêu cầu quyền Admin)
    // ─────────────────────────────────────────────
    /// <summary>
    /// Lấy danh sách toàn bộ người dùng trong hệ thống (Chỉ Admin).
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _authService.GetAllUsersAsync();
        return Ok(users);
    }

    // ─────────────────────────────────────────────
    // GET /api/auth/users/{id} (Yêu cầu quyền Admin)
    // ─────────────────────────────────────────────
    /// <summary>
    /// Lấy thông tin chi tiết một người dùng theo ID (Chỉ Admin).
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("users/{id:int}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var result = await _authService.GetUserProfileAsync(id);
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    // ─────────────────────────────────────────────
    // PRIVATE HELPERS
    // ─────────────────────────────────────────────
    private async Task<IActionResult> ExecuteAssignRoleAsync(int targetUserId, UserRole newRole)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId.HasValue && currentUserId.Value == targetUserId && newRole != UserRole.Admin)
        {
            return BadRequest(new AuthResponseDto
            {
                Success = false,
                Message = "Không thể tự hạ quyền Admin của chính mình."
            });
        }

        var result = await _authService.AssignRoleAsync(targetUserId, newRole);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    private BadRequestObjectResult BadRequestFromModelState(string fallbackMessage)
    {
        var errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .ToList();

        return BadRequest(new AuthResponseDto
        {
            Success = false,
            Message = errors.FirstOrDefault() ?? fallbackMessage,
            Errors = errors.Count > 0 ? errors : null
        });
    }

    private int? GetCurrentUserId()
    {
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(idClaim, out var userId))
        {
            return userId;
        }
        return null;
    }
}
