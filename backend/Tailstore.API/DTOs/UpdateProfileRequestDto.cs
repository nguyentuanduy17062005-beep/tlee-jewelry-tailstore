using System.ComponentModel.DataAnnotations;

namespace Tailstore.API.DTOs;

/// <summary>
/// DTO gửi lên khi người dùng cập nhật thông tin cá nhân.
/// </summary>
public class UpdateProfileRequestDto
{
    [MaxLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
    public string? FirstName { get; set; }

    [MaxLength(100, ErrorMessage = "Họ không được vượt quá 100 ký tự")]
    public string? LastName { get; set; }

    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự")]
    public string? Phone { get; set; }
}
