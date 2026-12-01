using Tailstore.API.DTOs;
using Tailstore.API.Models;

namespace Tailstore.API.Services;

/// <summary>
/// Giao diện dịch vụ xác thực và phân quyền người dùng (JWT, BCrypt hash, Role management).
/// </summary>
public interface IAuthService
{
    /// <summary>Đăng ký tài khoản người dùng mới.</summary>
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);

    /// <summary>Đăng nhập bằng Email và Password, phát hành JWT token.</summary>
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);

    /// <summary>Lấy thông tin cá nhân của người dùng theo Id.</summary>
    Task<AuthResponseDto> GetUserProfileAsync(int userId);

    /// <summary>Cập nhật hồ sơ người dùng.</summary>
    Task<AuthResponseDto> UpdateProfileAsync(int userId, UpdateProfileRequestDto dto);

    /// <summary>Đổi mật khẩu người dùng sau khi xác thực mật khẩu cũ.</summary>
    Task<AuthResponseDto> ChangePasswordAsync(int userId, ChangePasswordRequestDto dto);

    /// <summary>Làm mới JWT Access Token cho người dùng đang đăng nhập.</summary>
    Task<AuthResponseDto> RefreshTokenAsync(int userId);

    /// <summary>Phân quyền người dùng (Admin/Customer) - chỉ dành cho tài khoản Admin.</summary>
    Task<AuthResponseDto> AssignRoleAsync(int targetUserId, UserRole newRole);

    /// <summary>Lấy danh sách người dùng trong hệ thống (dành cho Admin quản lý).</summary>
    Task<IEnumerable<UserInfoDto>> GetAllUsersAsync();

    /// <summary>Tạo JWT Access Token chứa Claims và Role của người dùng.</summary>
    string GenerateJwtToken(User user);

    /// <summary>Hash mật khẩu an toàn sử dụng BCrypt.</summary>
    string HashPassword(string password);

    /// <summary>Xác thực mật khẩu plaintext với BCrypt hash.</summary>
    bool VerifyPassword(string password, string passwordHash);
}
