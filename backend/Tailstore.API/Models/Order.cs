namespace Tailstore.API.Models;

/// <summary>
/// Đơn hàng của khách hàng. TotalAmount lưu tổng tiền tại thời điểm đặt hàng.
/// </summary>
public class Order
{
    public int Id { get; set; }

    // --- FK ---
    public int UserId { get; set; }

    /// <summary>Trạng thái đơn hàng – sử dụng enum OrderStatus.</summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>Tổng tiền đơn hàng – HasPrecision(18,2) trong DbContext.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>FK tới bảng Address – nullable vì có thể chưa chọn địa chỉ.</summary>
    public int? ShippingAddressId { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // --- Navigation ---
    public User User { get; set; } = null!;
    public Address? ShippingAddress { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
