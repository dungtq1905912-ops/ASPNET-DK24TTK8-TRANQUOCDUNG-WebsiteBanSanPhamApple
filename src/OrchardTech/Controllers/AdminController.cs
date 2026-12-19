using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using OrchardTech.Models;

namespace OrchardTech.Controllers
{
    [Authorize(Roles = "QuanTriVien")]
    [Route("admin")]
    public class AdminController : Controller
    {
        private readonly OrchardTechContext _db;
        public AdminController(OrchardTechContext db) => _db = db;

        [HttpGet("")]

        public async Task<IActionResult> Index(string? period = "all")
        {
            DateTime today = DateTime.Today;
            DateTime fromDate;
            period = period?.ToLowerInvariant();

            switch (period)
            {
                case "today": fromDate = today; break;
                case "yesterday": fromDate = today.AddDays(-1); break;
                case "week": fromDate = today.AddDays(-6); break;
                case "quarter": fromDate = today.AddMonths(-3); break;
                case "year": fromDate = new DateTime(today.Year, 1, 1); break;
                case "all": fromDate = DateTime.MinValue; break;
                case "month":
                default: period = "month"; fromDate = today.AddDays(-29); break;
            }

            var ordersQuery = _db.DonHangs.AsNoTracking().Where(o => o.NgayTao < today.AddDays(1));
            if (fromDate > DateTime.MinValue)
                ordersQuery = ordersQuery.Where(o => o.NgayTao >= fromDate);
            if (period == "yesterday")
                ordersQuery = ordersQuery.Where(o => o.NgayTao < today);

            var vm = new DashboardVM
            {
                Period = period ?? "month",
                TotalOrders = await ordersQuery.CountAsync(),
                TotalRevenue = await ordersQuery.Where(o => o.TrangThai == 3).SumAsync(o => (decimal?)o.TongTien) ?? 0m,
                PendingOrders = await ordersQuery.CountAsync(o => o.TrangThai == 0 || o.TrangThai == 1)
            };
            var itemsQuery = ordersQuery.Where(o => o.TrangThai == 3)
                .SelectMany(o => o.ChiTietDonHangs)
                .Where(i => i.SanPham != null);

            vm.TopByQty = await itemsQuery
                .GroupBy(i => new { i.SanPhamId, i.SanPham!.Ten, i.SanPham!.HinhAnh })
                .Select(g => new TopQtyVM
                {
                    SanPhamId = g.Key.SanPhamId,
                    Ten = g.Key.Ten ?? "(Sản phẩm)",
                    HinhAnh = g.Key.HinhAnh,
                    SoLuongBan = g.Sum(x => x.SoLuong),

                    TongDoanhThu = g.Sum(x => ((decimal?)x.DonGia * x.SoLuong) ?? 0m)
                })
                .OrderByDescending(x => x.SoLuongBan)
                .ThenByDescending(x => x.TongDoanhThu)
                .Take(10)
                .ToListAsync();


            ViewData["Title"] = "Tổng quan";
            return View(vm);
        }
    }

    public class DashboardVM
    {
        public string Period { get; set; } = "month";

        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }

        public int PendingOrders { get; set; }

        public List<TopQtyVM> TopByQty { get; set; } = new();
    }

    public class TopQtyVM
    {
        public int SanPhamId { get; set; }
        public string Ten { get; set; } = "";
        public string? HinhAnh { get; set; }
        public int SoLuongBan { get; set; }
        public decimal TongDoanhThu { get; set; }
        public decimal GiaTrungBinh => SoLuongBan == 0 ? 0 : decimal.Round(TongDoanhThu / SoLuongBan, 0);
    }
}
