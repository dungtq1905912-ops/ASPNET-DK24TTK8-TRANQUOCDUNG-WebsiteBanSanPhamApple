using System.Security.Claims;
using OrchardTech.Models;
using OrchardTech.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OrchardTech.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("account/orders")]
public class MyOrdersController(OrchardTechContext db) : Controller
{
    private int AccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        const int pageSize = 10;
        var query = db.OrdersForAccount(AccountId);
        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var orders = await query
            .OrderByDescending(o => o.NgayTao).ThenByDescending(o => o.DonHangId)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(o => new
            {
                o.DonHangId, o.MaDon, o.NgayTao, o.TrangThai, o.TongTien,
                SoLuong = o.ChiTietDonHangs.Sum(i => i.SoLuong),
                Product = o.ChiTietDonHangs.OrderBy(i => i.ChiTietDonHangId)
                    .Select(i => i.SanPham).FirstOrDefault()
            })
            .Select(o => new OrderSummaryVM(o.DonHangId, o.MaDon, o.NgayTao, o.TrangThai,
                o.TongTien, o.SoLuong, o.Product!.Ten, o.Product.HinhAnh))
            .ToListAsync();

        return View(new OrderHistoryVM(orders, page, totalPages, total));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id, int page = 1)
    {
        var order = await db.GetOrderForAccountAsync(AccountId, id);
        if (order == null) return NotFound();

        ViewData["HistoryPage"] = page;
        return View(order);
    }
}
