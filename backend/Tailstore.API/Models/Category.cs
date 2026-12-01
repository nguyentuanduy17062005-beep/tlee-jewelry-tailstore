namespace Tailstore.API.Models;

/// <summary>
/// Danh mục sản phẩm (nhẫn, dây chuyền, vòng tay…).
/// </summary>
public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Slug URL-friendly, dùng làm unique index (ví dụ: "nhan-vang").</summary>
    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // --- Navigation ---
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
