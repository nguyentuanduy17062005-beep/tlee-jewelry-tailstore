namespace Tailstore.API.Models;

/// <summary>
/// Sản phẩm trang sức TLEE JEWELRY.
/// </summary>
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Slug URL-friendly, dùng làm unique index (ví dụ: "nhan-vang-dinh-da-aurora").</summary>
    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>Giá bán – HasPrecision(18,2) trong DbContext.</summary>
    public decimal Price { get; set; }

    /// <summary>Giá gốc (trước giảm giá) – nullable, HasPrecision(18,2).</summary>
    public decimal? CompareAtPrice { get; set; }

    public int Stock { get; set; }
    public string? ImageUrl { get; set; }

    // --- FK ---
    public int CategoryId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // --- Navigation ---
    public Category Category { get; set; } = null!;
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
