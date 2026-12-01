using System.ComponentModel.DataAnnotations;

namespace Tailstore.API.DTOs;

/// <summary>
/// DTO trả về thông tin sản phẩm trang sức.
/// </summary>
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO tạo mới sản phẩm (chỉ Admin).
/// </summary>
public class CreateProductRequestDto
{
    [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
    [MaxLength(300, ErrorMessage = "Tên sản phẩm tối đa 300 ký tự")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300, ErrorMessage = "Slug tối đa 300 ký tự")]
    public string? Slug { get; set; }

    [MaxLength(3000)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá bán không được âm")]
    public decimal Price { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá gốc không được âm")]
    public decimal? CompareAtPrice { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm")]
    public int Stock { get; set; } = 0;

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "CategoryId là bắt buộc")]
    [Range(1, int.MaxValue, ErrorMessage = "CategoryId không hợp lệ")]
    public int CategoryId { get; set; }
}

/// <summary>
/// DTO cập nhật sản phẩm (chỉ Admin).
/// </summary>
public class UpdateProductRequestDto
{
    [MaxLength(300, ErrorMessage = "Tên sản phẩm tối đa 300 ký tự")]
    public string? Name { get; set; }

    [MaxLength(300, ErrorMessage = "Slug tối đa 300 ký tự")]
    public string? Slug { get; set; }

    [MaxLength(3000)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá bán không được âm")]
    public decimal? Price { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá gốc không được âm")]
    public decimal? CompareAtPrice { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm")]
    public int? Stock { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId không hợp lệ")]
    public int? CategoryId { get; set; }
}

/// <summary>
/// DTO phân trang tổng quát cho danh sách API.
/// </summary>
public class PagedResultDto<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
}
