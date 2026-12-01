namespace Tailstore.API.Models;

/// <summary>
/// Sản phẩm trong giỏ hàng của một người dùng cụ thể (quan hệ N-N User ↔ Product qua bảng trung gian).
/// </summary>
public class CartItem
{
    public int Id { get; set; }

    // --- FK ---
    public int UserId { get; set; }
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // --- Navigation ---
    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
