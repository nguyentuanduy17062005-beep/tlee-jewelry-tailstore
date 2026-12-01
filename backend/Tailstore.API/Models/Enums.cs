namespace Tailstore.API.Models;

/// <summary>
/// Trạng thái đơn hàng trong vòng đời xử lý.
/// </summary>
public enum OrderStatus
{
    Pending = 0,      // Chờ xác nhận
    Confirmed = 1,    // Đã xác nhận
    Processing = 2,   // Đang xử lý / chuẩn bị hàng
    Shipped = 3,      // Đã giao cho vận chuyển
    Delivered = 4,    // Giao thành công
    Cancelled = 5,    // Đã hủy
    Refunded = 6      // Đã hoàn tiền
}

/// <summary>
/// Vai trò người dùng trong hệ thống.
/// </summary>
public enum UserRole
{
    Customer = 0,
    Admin = 1
}
