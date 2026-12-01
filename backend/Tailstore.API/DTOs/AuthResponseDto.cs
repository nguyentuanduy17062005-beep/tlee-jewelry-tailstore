namespace Tailstore.API.DTOs;

/// <summary>
/// DTO phản hồi kết quả xác thực (Đăng ký, Đăng nhập, Lấy thông tin user).
/// </summary>
public class AuthResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;

    /// <summary>JWT Token dùng để xác thực các request tiếp theo.</summary>
    public string? Token { get; set; }

    /// <summary>Loại token xác thực (mặc định Bearer).</summary>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>Thời điểm hết hạn của JWT Token (UTC).</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Thông tin người dùng đã xác thực.</summary>
    public UserInfoDto? User { get; set; }

    /// <summary>Danh sách chi tiết lỗi validation (nếu có).</summary>
    public List<string>? Errors { get; set; }
}

/// <summary>
/// Thông tin tóm tắt người dùng trả về trong phiên xác thực.
/// </summary>
public class UserInfoDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? Phone { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
