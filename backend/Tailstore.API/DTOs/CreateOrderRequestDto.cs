using System.ComponentModel.DataAnnotations;
using Tailstore.API.Models;

namespace Tailstore.API.DTOs;

public class CreateOrderRequestDto
{
    [Required(ErrorMessage = "Họ và tên là bắt buộc")]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email là bắt buộc")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Địa chỉ nhận hàng là bắt buộc")]
    [MaxLength(255)]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tỉnh / Thành phố là bắt buộc")]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Quận / Huyện là bắt buộc")]
    [MaxLength(100)]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phường / Xã là bắt buộc")]
    [MaxLength(100)]
    public string Ward { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Notes { get; set; }

    public string PaymentMethod { get; set; } = "cod";

    public decimal ShippingFee { get; set; } = 30000;
    public decimal DiscountAmount { get; set; } = 0;
    public string? CouponCode { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Đơn hàng phải có ít nhất một sản phẩm")]
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public int? ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string? Image { get; set; }
}

public class OrderResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    public string? OrderCode { get; set; }
    public decimal TotalAmount { get; set; }
}

/// <summary>
/// DTO dành cho Admin cập nhật trạng thái đơn hàng.
/// </summary>
public class UpdateOrderStatusRequestDto
{
    [Required(ErrorMessage = "Trạng thái đơn hàng là bắt buộc")]
    [EnumDataType(typeof(OrderStatus), ErrorMessage = "Trạng thái đơn hàng không hợp lệ")]
    public OrderStatus Status { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}
