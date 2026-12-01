using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tailstore.API.Data;
using Tailstore.API.DTOs;
using Tailstore.API.Helpers;
using Tailstore.API.Models;

namespace Tailstore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly TailstoreDbContext _db;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(TailstoreDbContext db, ILogger<OrdersController> logger)
    {
        _db = db;
        _logger = logger;
    }

    // ─────────────────────────────────────────────
    // POST /api/orders – Tạo đơn hàng mới
    // ─────────────────────────────────────────────
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(new OrderResponseDto
            {
                Success = false,
                Message = errors.FirstOrDefault() ?? "Dữ liệu đơn hàng không hợp lệ"
            });
        }

        if (dto.Items == null || dto.Items.Count == 0)
        {
            return BadRequest(new OrderResponseDto
            {
                Success = false,
                Message = "Giỏ hàng không có sản phẩm nào để thanh toán."
            });
        }

        try
        {
            // 1. Ưu tiên User đã đăng nhập JWT, nếu không thì tìm theo Email hoặc tạo Guest User
            User? user = null;
            var currentUserId = GetCurrentUserId();
            if (currentUserId.HasValue)
            {
                user = await _db.Users.FindAsync(currentUserId.Value);
            }

            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            user ??= await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

            if (user == null)
            {
                var nameParts = dto.FullName.Trim().Split(' ', 2);
                user = new User
                {
                    Email = normalizedEmail,
                    FirstName = nameParts.Length > 0 ? nameParts[0] : dto.FullName,
                    LastName = nameParts.Length > 1 ? nameParts[1] : "",
                    Phone = dto.Phone.Trim(),
                    PasswordHash = "GUEST_ORDER_NO_PASSWORD",
                    Role = UserRole.Customer,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.Users.Add(user);
                await _db.SaveChangesAsync();
            }

            // 2. Tạo hoặc lưu Address
            var address = new Address
            {
                UserId = user.Id,
                FullName = dto.FullName.Trim(),
                Phone = dto.Phone.Trim(),
                Street = dto.Address.Trim(),
                Ward = dto.Ward.Trim(),
                District = dto.District.Trim(),
                City = dto.City.Trim(),
                IsDefault = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _db.Addresses.Add(address);
            await _db.SaveChangesAsync();

            // 3. Đảm bảo có Category mặc định
            var defaultCategory = await _db.Categories.FirstOrDefaultAsync();
            if (defaultCategory == null)
            {
                defaultCategory = new Category
                {
                    Name = "Trang sức TLEE",
                    Slug = "trang-suc-tlee",
                    Description = "Bộ sưu tập trang sức cao cấp TLEE JEWELRY"
                };
                _db.Categories.Add(defaultCategory);
                await _db.SaveChangesAsync();
            }

            // 4. Tính toán tổng tiền và tạo Order
            decimal subtotal = 0;
            var orderDetails = new List<OrderDetail>();

            foreach (var item in dto.Items)
            {
                var price = Math.Max(0, item.Price);
                var qty = Math.Max(1, item.Quantity);
                subtotal += price * qty;

                // Tìm hoặc tạo Product
                Product? product = null;
                if (item.ProductId.HasValue && item.ProductId.Value > 0)
                {
                    product = await _db.Products.FindAsync(item.ProductId.Value);
                }

                if (product == null && !string.IsNullOrWhiteSpace(item.Name))
                {
                    product = await _db.Products.FirstOrDefaultAsync(p => p.Name.ToLower() == item.Name.Trim().ToLower());
                }

                if (product == null)
                {
                    product = new Product
                    {
                        Name = string.IsNullOrWhiteSpace(item.Name) ? "Sản phẩm TLEE" : item.Name.Trim(),
                        Slug = SlugHelper.GenerateSlug(item.Name, "san-pham") + "-" + Guid.NewGuid().ToString("N")[..6],
                        Price = price,
                        Stock = 100,
                        ImageUrl = item.Image,
                        CategoryId = defaultCategory.Id,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    _db.Products.Add(product);
                    await _db.SaveChangesAsync();
                }

                orderDetails.Add(new OrderDetail
                {
                    ProductId = product.Id,
                    Quantity = qty,
                    UnitPrice = price
                });
            }

            // Tính tổng tiền sau phí ship và giảm giá
            decimal totalAmount = Math.Max(0, subtotal + dto.ShippingFee - dto.DiscountAmount);

            var noteBuilder = new List<string>();
            if (!string.IsNullOrWhiteSpace(dto.Notes)) noteBuilder.Add($"Ghi chú: {dto.Notes.Trim()}");
            noteBuilder.Add($"Phương thức: {(dto.PaymentMethod == "bank" ? "Chuyển khoản ngân hàng" : "Thanh toán khi nhận hàng (COD)")}");
            if (!string.IsNullOrWhiteSpace(dto.CouponCode)) noteBuilder.Add($"Mã giảm giá: {dto.CouponCode}");

            var order = new Order
            {
                UserId = user.Id,
                ShippingAddressId = address.Id,
                Status = OrderStatus.Pending,
                TotalAmount = totalAmount,
                Notes = string.Join(" | ", noteBuilder),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            // Gán OrderId cho các OrderDetail
            foreach (var detail in orderDetails)
            {
                detail.OrderId = order.Id;
            }
            _db.OrderDetails.AddRange(orderDetails);
            await _db.SaveChangesAsync();

            var orderCode = $"TLEE{order.Id:D6}";
            _logger.LogInformation("Đơn hàng mới đã được tạo: {OrderCode} - Tổng tiền: {TotalAmount:N0}₫", orderCode, totalAmount);

            return Ok(new OrderResponseDto
            {
                Success = true,
                Message = $"Đặt hàng thành công! Đơn hàng {orderCode} đang được chuẩn bị.",
                OrderId = order.Id,
                OrderCode = orderCode,
                TotalAmount = totalAmount
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi xử lý đặt hàng: {Message}", ex.Message);
            return StatusCode(500, new OrderResponseDto
            {
                Success = false,
                Message = "Đã xảy ra lỗi khi tạo đơn hàng. Vui lòng thử lại sau."
            });
        }
    }

    // ─────────────────────────────────────────────
    // GET /api/orders/my-orders – Lịch sử đơn hàng của người dùng đăng nhập
    // ─────────────────────────────────────────────
    [Authorize]
    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
            return Unauthorized(new { message = "Bạn cần đăng nhập để xem lịch sử đơn hàng." });

        var orders = await _db.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId.Value)
            .Include(o => o.ShippingAddress)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return Ok(orders.Select(MapOrderResponse));
    }

    // ─────────────────────────────────────────────
    // GET /api/orders – Danh sách đơn hàng (Chỉ Admin)
    // ─────────────────────────────────────────────
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAllOrders(
        [FromQuery] OrderStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Orders
            .AsNoTracking()
            .Include(o => o.ShippingAddress)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        var totalCount = await query.CountAsync();
        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedResultDto<object>
        {
            Items = orders.Select(MapOrderResponse).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    // ─────────────────────────────────────────────
    // PATCH /api/orders/{id}/status – Cập nhật trạng thái đơn hàng (Chỉ Admin)
    // ─────────────────────────────────────────────
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var order = await _db.Orders.FindAsync(id);
        if (order == null)
            return NotFound(new { message = "Không tìm thấy đơn hàng." });

        order.Status = dto.Status;
        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            order.Notes = string.IsNullOrWhiteSpace(order.Notes)
                ? dto.Notes.Trim()
                : $"{order.Notes} | Admin: {dto.Notes.Trim()}";
        }
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(new OrderResponseDto
        {
            Success = true,
            Message = $"Cập nhật trạng thái đơn hàng TLEE{order.Id:D6} thành {order.Status}.",
            OrderId = order.Id,
            OrderCode = $"TLEE{order.Id:D6}",
            TotalAmount = order.TotalAmount
        });
    }

    // ─────────────────────────────────────────────
    // GET /api/orders/{id} – Xem thông tin đơn hàng
    // ─────────────────────────────────────────────
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .Include(o => o.ShippingAddress)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound(new { message = "Không tìm thấy đơn hàng." });
        }

        return Ok(MapOrderResponse(order));
    }

    private static object MapOrderResponse(Order order) => new
    {
        orderId = order.Id,
        orderCode = $"TLEE{order.Id:D6}",
        status = order.Status.ToString(),
        totalAmount = order.TotalAmount,
        createdAt = order.CreatedAt,
        notes = order.Notes,
        shippingAddress = order.ShippingAddress == null ? null : new
        {
            order.ShippingAddress.FullName,
            order.ShippingAddress.Phone,
            order.ShippingAddress.Street,
            order.ShippingAddress.Ward,
            order.ShippingAddress.District,
            order.ShippingAddress.City
        },
        items = order.OrderDetails.Select(od => new
        {
            productId = od.ProductId,
            productName = od.Product?.Name ?? "Sản phẩm TLEE",
            unitPrice = od.UnitPrice,
            quantity = od.Quantity,
            total = od.UnitPrice * od.Quantity
        })
    };

    private int? GetCurrentUserId()
    {
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(idClaim, out var userId) ? userId : null;
    }
}
