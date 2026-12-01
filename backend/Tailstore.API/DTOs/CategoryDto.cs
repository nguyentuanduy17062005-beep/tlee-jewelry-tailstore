using System.ComponentModel.DataAnnotations;

namespace Tailstore.API.DTOs;

/// <summary>
/// DTO trả về thông tin danh mục sản phẩm.
/// </summary>
public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int ProductCount { get; set; }
}

/// <summary>
/// DTO tạo mới danh mục (chỉ Admin).
/// </summary>
public class CreateCategoryRequestDto
{
    [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
    [MaxLength(200, ErrorMessage = "Tên danh mục tối đa 200 ký tự")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "Slug tối đa 200 ký tự")]
    public string? Slug { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

/// <summary>
/// DTO cập nhật danh mục (chỉ Admin).
/// </summary>
public class UpdateCategoryRequestDto
{
    [MaxLength(200, ErrorMessage = "Tên danh mục tối đa 200 ký tự")]
    public string? Name { get; set; }

    [MaxLength(200, ErrorMessage = "Slug tối đa 200 ký tự")]
    public string? Slug { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}
