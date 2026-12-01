using System.ComponentModel.DataAnnotations;
using Tailstore.API.Models;

namespace Tailstore.API.DTOs;

/// <summary>
/// DTO dành cho Admin phân quyền người dùng (Customer / Admin).
/// </summary>
public class AssignRoleRequestDto
{
    [Required(ErrorMessage = "UserId là bắt buộc")]
    [Range(1, int.MaxValue, ErrorMessage = "UserId phải lớn hơn 0")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Role là bắt buộc (Customer hoặc Admin)")]
    [EnumDataType(typeof(UserRole), ErrorMessage = "Role không hợp lệ (chỉ chấp nhận Customer hoặc Admin)")]
    public UserRole Role { get; set; }
}

/// <summary>
/// DTO cập nhật vai trò người dùng theo ID trên route.
/// </summary>
public class UpdateRoleRequestDto
{
    [Required(ErrorMessage = "Role là bắt buộc (Customer hoặc Admin)")]
    [EnumDataType(typeof(UserRole), ErrorMessage = "Role không hợp lệ (chỉ chấp nhận Customer hoặc Admin)")]
    public UserRole Role { get; set; }
}
