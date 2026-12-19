using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using OrchardTech.Models;
using OrchardTech.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OrchardTech.Controllers
{
    public class OrderTrackingController : Controller
    {
        private readonly OrchardTechContext _db;
        public OrderTrackingController(OrchardTechContext db) => _db = db;


        [HttpGet("/tra-cuu-don")]
        public IActionResult Index() => View(new OrderTrackingVM());


        [HttpPost("/tra-cuu-don")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(OrderTrackingVM input)
        {
            if (string.IsNullOrWhiteSpace(input.PhoneOrEmail))
            {
                ModelState.AddModelError("", "Vui lòng nhập Số điện thoại để tra cứu.");
                return View(input);
            }

            var phone = input.PhoneOrEmail.Trim();
            int? accountId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

            // Lấy ĐƠN MỚI NHẤT theo số điện thoại
            var order = await _db.DonHangs
                .AsNoTracking()
                .Where(o => o.DienThoai == phone)
                .Where(o => o.MaNguoiDung == null || o.MaNguoiDung == accountId)
                .OrderByDescending(o => o.NgayTao)
                .Select(o => new
                {
                    o.DonHangId,
                    o.MaDon,
                    o.HoTen,
                    o.DienThoai,
                    o.DiaChi,
                    o.TongTien,
                    o.NgayTao,
                    o.GhiChu,
                    o.PhuongThucThanhToan,
                    o.TrangThai        
                })
                .FirstOrDefaultAsync();

            if (order == null)
            {
                ModelState.AddModelError("", "Không tìm thấy đơn hàng nào khớp với số điện thoại này.");
                return View(input);
            }

            // LẤY CHI TIẾT ĐƠN
            List<OrderItemVM> items = await _db.ChiTietDonHangs
                .AsNoTracking()
                .Where(c => c.DonHangId == order.DonHangId)
                .Join(_db.SanPhams.AsNoTracking(),
                      c => c.SanPhamId,
                      s => s.SanPhamId,
                      (c, s) => new OrderItemVM
                      {
                          TenSanPham = s.Ten,
                          SoLuong = c.SoLuong,
                          DonGia = c.DonGia,
                          HinhAnh = s.HinhAnh
                      })
                .ToListAsync();

    
            var vm = new OrderTrackingVM
            {
                MaDon = order.MaDon,
                PhoneOrEmail = phone,
                DonHangId = order.DonHangId,
                TenKhach = order.HoTen ?? "",
                SoDienThoai = order.DienThoai ?? "",
                Email = "", 
                DiaChi = order.DiaChi ?? "",
                TrangThaiText = DonHang.StatusText(order.TrangThai),
                TongTien = order.TongTien,
                CreatedAt = order.NgayTao,
                Items = items
            };

            return View(vm);
        }
    }
}
