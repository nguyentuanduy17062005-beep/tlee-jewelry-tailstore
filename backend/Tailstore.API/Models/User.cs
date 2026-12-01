namespace Tailstore.API.Models;

/// <summary>
/// Người dùng hệ thống – mật khẩu chỉ lưu dưới dạng BCrypt hash, KHÔNG lưu plaintext.
/// </summary>
public class User
{
    public int Id { get; set; }

    /// <summary>Địa chỉ email (unique index).</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>BCrypt hash của mật khẩu – không bao giờ lưu plaintext.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public UserRole Role { get; set; } = UserRole.Customer;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // --- Navigation properties ---
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
}
