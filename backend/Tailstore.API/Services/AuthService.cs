using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Tailstore.API.Data;
using Tailstore.API.DTOs;
using Tailstore.API.Models;
using BC = BCrypt.Net.BCrypt;

namespace Tailstore.API.Services;

/// <summary>
/// Service xử lý toàn bộ logic nghiệp vụ xác thực người dùng, băm mật khẩu BCrypt,
/// cấp phát JWT token và phân quyền Admin/Customer.
/// </summary>
public class AuthService : IAuthService
{
    private readonly TailstoreDbContext _db;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        TailstoreDbContext db,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _db = db;
        _configuration = configuration;
        _logger = logger;
    }

    private const string GuestPasswordSentinel = "GUEST_ORDER_NO_PASSWORD";

    // ─────────────────────────────────────────────
    // ĐĂNG KÝ (REGISTER)
    // ─────────────────────────────────────────────
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        // 1. Kiểm tra email trùng lặp (cho phép nâng cấp tài khoản guest đã từng đặt hàng)
        var existingUser = await _db.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

        if (existingUser != null && existingUser.PasswordHash != GuestPasswordSentinel)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Email này đã được đăng ký. Vui lòng sử dụng email khác hoặc đăng nhập."
            };
        }

        // 2. Hash mật khẩu bằng BCrypt
        var passwordHash = HashPassword(dto.Password);

        // 3. Khởi tạo hoặc nâng cấp User (user đăng ký thực tế đầu tiên được gán Admin)
        var hasRegisteredUsers = await _db.Users
            .AnyAsync(u => u.PasswordHash != GuestPasswordSentinel);
        var role = hasRegisteredUsers ? UserRole.Customer : UserRole.Admin;

        User user;
        if (existingUser != null)
        {
            existingUser.PasswordHash = passwordHash;
            if (!string.IsNullOrWhiteSpace(dto.FirstName)) existingUser.FirstName = dto.FirstName.Trim();
            if (!string.IsNullOrWhiteSpace(dto.LastName)) existingUser.LastName = dto.LastName.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Phone)) existingUser.Phone = dto.Phone.Trim();
            existingUser.Role = role;
            existingUser.UpdatedAt = DateTime.UtcNow;
            user = existingUser;
        }
        else
        {
            user = new User
            {
                Email = normalizedEmail,
                PasswordHash = passwordHash,
                FirstName = dto.FirstName?.Trim() ?? string.Empty,
                LastName = dto.LastName?.Trim() ?? string.Empty,
                Phone = dto.Phone?.Trim(),
                Role = role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _db.Users.Add(user);
        }

        await _db.SaveChangesAsync();

        _logger.LogInformation("Đăng ký thành công người dùng mới: {Email} (Role: {Role})", user.Email, user.Role);

        var message = role == UserRole.Admin
            ? "Đăng ký thành công! Bạn là người dùng đầu tiên nên được chỉ định làm Quản trị viên (Admin)."
            : "Đăng ký tài khoản thành công! Chào mừng bạn đến với TLEE JEWELRY.";

        return BuildAuthSuccessResponse(user, message, includeToken: true);
    }

    // ─────────────────────────────────────────────
    // ĐĂNG NHẬP (LOGIN)
    // ─────────────────────────────────────────────
    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        // 1. Tìm user theo Email
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

        // 2. Kiểm tra mật khẩu bằng BCrypt Verify
        if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Đăng nhập thất bại cho email: {Email}", dto.Email);
            return new AuthResponseDto
            {
                Success = false,
                Message = "Email hoặc mật khẩu không chính xác. Vui lòng thử lại."
            };
        }

        _logger.LogInformation("Người dùng đăng nhập thành công: {Email} (Role: {Role})", user.Email, user.Role);

        var displayName = !string.IsNullOrWhiteSpace(user.FirstName)
            ? user.FirstName
            : user.Email;

        return BuildAuthSuccessResponse(user, $"Đăng nhập thành công! Xin chào, {displayName}.", includeToken: true);
    }

    // ─────────────────────────────────────────────
    // LẤY PROFILE NGƯỜI DÙNG
    // ─────────────────────────────────────────────
    public async Task<AuthResponseDto> GetUserProfileAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Không tìm thấy thông tin người dùng."
            };
        }

        return new AuthResponseDto
        {
            Success = true,
            Message = "Lấy thông tin thành công.",
            User = MapToUserInfoDto(user)
        };
    }

    // ─────────────────────────────────────────────
    // CẬP NHẬT HỒ SƠ (UPDATE PROFILE)
    // ─────────────────────────────────────────────
    public async Task<AuthResponseDto> UpdateProfileAsync(int userId, UpdateProfileRequestDto dto)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Không tìm thấy người dùng."
            };
        }

        if (dto.FirstName != null) user.FirstName = dto.FirstName.Trim();
        if (dto.LastName != null) user.LastName = dto.LastName.Trim();
        if (dto.Phone != null) user.Phone = dto.Phone.Trim();

        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new AuthResponseDto
        {
            Success = true,
            Message = "Cập nhật thông tin cá nhân thành công.",
            User = MapToUserInfoDto(user)
        };
    }

    // ─────────────────────────────────────────────
    // ĐỔI MẬT KHẨU (CHANGE PASSWORD)
    // ─────────────────────────────────────────────
    public async Task<AuthResponseDto> ChangePasswordAsync(int userId, ChangePasswordRequestDto dto)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Không tìm thấy người dùng."
            };
        }

        // Xác thực mật khẩu cũ
        if (!VerifyPassword(dto.CurrentPassword, user.PasswordHash))
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Mật khẩu hiện tại không chính xác."
            };
        }

        // Băm mật khẩu mới và lưu
        user.PasswordHash = HashPassword(dto.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Người dùng {UserId} đổi mật khẩu thành công.", userId);

        return new AuthResponseDto
        {
            Success = true,
            Message = "Đổi mật khẩu thành công."
        };
    }

    // ─────────────────────────────────────────────
    // LÀM MỚI JWT TOKEN (REFRESH TOKEN)
    // ─────────────────────────────────────────────
    public async Task<AuthResponseDto> RefreshTokenAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null || user.PasswordHash == GuestPasswordSentinel)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Không tìm thấy tài khoản hợp lệ để làm mới token."
            };
        }

        return BuildAuthSuccessResponse(user, "Làm mới token thành công.", includeToken: true);
    }

    // ─────────────────────────────────────────────
    // PHÂN QUYỀN NGƯỜI DÙNG (ASSIGN ROLE - ADMIN ONLY)
    // ─────────────────────────────────────────────
    public async Task<AuthResponseDto> AssignRoleAsync(int targetUserId, UserRole newRole)
    {
        if (!Enum.IsDefined(typeof(UserRole), newRole))
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Vai trò không hợp lệ. Chỉ chấp nhận Customer hoặc Admin."
            };
        }

        var user = await _db.Users.FindAsync(targetUserId);
        if (user == null)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = $"Không tìm thấy người dùng có ID {targetUserId}."
            };
        }

        user.Role = newRole;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Phân quyền cho người dùng {Email} thành {Role}", user.Email, newRole);

        return new AuthResponseDto
        {
            Success = true,
            Message = $"Phân quyền thành công cho người dùng {user.Email} với vai trò: {newRole}.",
            User = MapToUserInfoDto(user)
        };
    }

    // ─────────────────────────────────────────────
    // DANH SÁCH NGƯỜI DÙNG (GET ALL USERS - ADMIN ONLY)
    // ─────────────────────────────────────────────
    public async Task<IEnumerable<UserInfoDto>> GetAllUsersAsync()
    {
        return await _db.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserInfoDto
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Phone = u.Phone,
                Role = u.Role.ToString(),
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();
    }

    // ─────────────────────────────────────────────
    // PHÁT HÀNH JWT TOKEN VỚI CLAIMS VÀ ROLE
    // ─────────────────────────────────────────────
    public string GenerateJwtToken(User user)
    {
        var secretKey = _configuration["JwtSettings:SecretKey"]
            ?? Environment.GetEnvironmentVariable("TAILSTORE_JWT_SECRET")
            ?? "TailstoreJewelrySecretKey2026SecureJwtAuthentication_TLEE_JWT_SECRET_KEY!";

        var issuer = _configuration["JwtSettings:Issuer"] ?? "Tailstore.API";
        var audience = _configuration["JwtSettings:Audience"] ?? "Tailstore.Client";
        var expiryMinutes = GetExpiryMinutes();

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, string.IsNullOrWhiteSpace(user.FirstName) ? user.Email : $"{user.FirstName} {user.LastName}".Trim()),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var expires = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    // ─────────────────────────────────────────────
    // BĂM MẬT KHẨU VÀ KIỂM TRA (BCRYPT)
    // ─────────────────────────────────────────────
    public string HashPassword(string password)
    {
        return BC.HashPassword(password, workFactor: 11);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        if (string.IsNullOrEmpty(passwordHash) || passwordHash == GuestPasswordSentinel)
            return false;

        try
        {
            return BC.Verify(password, passwordHash);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Lỗi xác thực BCrypt hash.");
            return false;
        }
    }

    // ─────────────────────────────────────────────
    // HELPERS
    // ─────────────────────────────────────────────
    private AuthResponseDto BuildAuthSuccessResponse(User user, string message, bool includeToken)
    {
        var expiryMinutes = GetExpiryMinutes();
        return new AuthResponseDto
        {
            Success = true,
            Message = message,
            Token = includeToken ? GenerateJwtToken(user) : null,
            ExpiresAt = includeToken ? DateTime.UtcNow.AddMinutes(expiryMinutes) : null,
            User = MapToUserInfoDto(user)
        };
    }
    private int GetExpiryMinutes()
    {
        if (int.TryParse(_configuration["JwtSettings:ExpiryMinutes"], out var minutes) && minutes > 0)
        {
            return minutes;
        }
        return 1440; // 24 giờ mặc định
    }

    private static UserInfoDto MapToUserInfoDto(User user)
    {
        return new UserInfoDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Phone = user.Phone,
            Role = user.Role.ToString(),
            CreatedAt = user.CreatedAt
        };
    }
}
