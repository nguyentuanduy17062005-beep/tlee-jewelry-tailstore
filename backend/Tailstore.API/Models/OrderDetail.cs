namespace Tailstore.API.Models;

/// <summary>
/// Chi tiết từng dòng sản phẩm trong đơn hàng (quan hệ N-N Order ↔ Product qua bảng trung gian).
/// UnitPrice lưu giá tại thời điểm đặt – không bị ảnh hưởng khi giá sản phẩm thay đổi sau.
/// </summary>
public class OrderDetail
{
    public int Id { get; set; }

    // --- FK ---
    public int OrderId { get; set; }
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    /// <summary>Đơn giá tại thời điểm đặt hàng – HasPrecision(18,2) trong DbContext.</summary>
    public decimal UnitPrice { get; set; }

    // --- Navigation ---
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
