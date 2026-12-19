using OrchardTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OrchardTech.Controllers;

[Authorize(Roles = "QuanTriVien")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("admin/users")]
public class UsersAdminController(OrchardTechContext db) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        q = q?.Trim();
        var users = db.NguoiDungs.AsNoTracking();
        if (!string.IsNullOrEmpty(q))
            users = users.Where(u => u.HoTen!.Contains(q) || u.Email!.Contains(q) || u.Sdt!.Contains(q));

        const int size = 15;
        int total = await users.CountAsync();
        int pages = Math.Max(1, (int)Math.Ceiling(total / (double)size));
        page = Math.Clamp(page, 1, pages);
        var rows = await users.OrderByDescending(u => u.MaNguoiDung)
            .Skip((page - 1) * size).Take(size)
            .Select(u => new UserRow(u.HoTen, u.Email, u.Sdt,
                u.VaiTro, u.TrangThai, u.NgayTao))
            .ToListAsync();
        return View(new UsersPage(rows, q, page, pages, total));
    }
}

public record UserRow(string? Name, string? Email, string? Phone, string Role, bool Active, DateTime Created);
public record UsersPage(List<UserRow> Rows, string? Query, int Page, int Pages, int Total);
