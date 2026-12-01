using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tailstore.API.Data;
using Tailstore.API.DTOs;
using Tailstore.API.Helpers;
using Tailstore.API.Models;

namespace Tailstore.API.Controllers;

/// <summary>
/// Quản lý danh mục sản phẩm (Public đọc, Admin thêm/sửa/xóa).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly TailstoreDbContext _db;

    public CategoriesController(TailstoreDbContext db)
    {
        _db = db;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                ImageUrl = c.ImageUrl,
                ProductCount = c.Products.Count
            })
            .ToListAsync();

        return Ok(categories);
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        var category = await _db.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                ImageUrl = c.ImageUrl,
                ProductCount = c.Products.Count
            })
            .FirstOrDefaultAsync();

        if (category == null)
            return NotFound(new { message = $"Không tìm thấy danh mục có ID {id}." });

        return Ok(category);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var baseSlug = SlugHelper.GenerateSlug(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name : dto.Slug, "category");
        var slugExists = await _db.Categories.AnyAsync(c => c.Slug == baseSlug);
        if (slugExists)
            return Conflict(new { message = $"Slug '{baseSlug}' đã tồn tại." });

        var category = new Category
        {
            Name = dto.Name.Trim(),
            Slug = baseSlug,
            Description = dto.Description?.Trim(),
            ImageUrl = dto.ImageUrl?.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            ProductCount = 0
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var category = await _db.Categories.FindAsync(id);
        if (category == null)
            return NotFound(new { message = $"Không tìm thấy danh mục có ID {id}." });

        if (!string.IsNullOrWhiteSpace(dto.Name))
            category.Name = dto.Name.Trim();

        if (!string.IsNullOrWhiteSpace(dto.Slug))
        {
            var newSlug = SlugHelper.GenerateSlug(dto.Slug, category.Slug);
            var slugConflict = await _db.Categories.AnyAsync(c => c.Slug == newSlug && c.Id != id);
            if (slugConflict)
                return Conflict(new { message = $"Slug '{newSlug}' đã tồn tại." });
            category.Slug = newSlug;
        }

        if (dto.Description != null)
            category.Description = dto.Description.Trim();
        if (dto.ImageUrl != null)
            category.ImageUrl = dto.ImageUrl.Trim();

        category.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var productCount = await _db.Products.CountAsync(p => p.CategoryId == id);

        return Ok(new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            ProductCount = productCount
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null)
            return NotFound(new { message = $"Không tìm thấy danh mục có ID {id}." });

        var hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
            return Conflict(new { message = "Không thể xóa danh mục đang chứa sản phẩm." });

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
