namespace Tailstore.API.Models;

/// <summary>
/// Địa chỉ giao hàng của khách hàng (1 user có nhiều địa chỉ, 1 địa chỉ mặc định).
/// </summary>
public class Address
{
    public int Id { get; set; }

    // --- FK ---
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;

    /// <summary>Phường / Xã</summary>
    public string Ward { get; set; } = string.Empty;

    /// <summary>Quận / Huyện</summary>
    public string District { get; set; } = string.Empty;

    /// <summary>Tỉnh / Thành phố</summary>
    public string City { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // --- Navigation ---
    public User User { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
