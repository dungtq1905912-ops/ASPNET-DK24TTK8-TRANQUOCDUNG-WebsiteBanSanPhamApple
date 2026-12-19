using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OrchardTech.Models;
using OrchardTech.Models.ViewModels;
using OrchardTech.Utils;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OrchardTech.Controllers
{
    [Authorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class CheckoutController : Controller
    {
        private readonly OrchardTechContext _db;
        public CheckoutController(OrchardTechContext db) => _db = db;

        private int AccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /checkout
        [HttpGet("/checkout")]
        public async Task<IActionResult> Index()
        {
            var cart = HttpContext.GetCart();

            if (cart.Items == null || !cart.Items.Any())
                return Redirect("/cart");

            var accountId = AccountId;
            var customer = await _db.NguoiDungs.AsNoTracking().SingleOrDefaultAsync(x => x.MaNguoiDung == accountId);
            var vm = new CheckoutVM
            {
                HoTen = customer?.HoTen ?? User.FindFirstValue("HoTen") ?? "",
                DienThoai = customer?.Sdt ?? "",
                DiaChi = customer?.DiaChi ?? "",
                Items = cart.Items,
                SubTotal = cart.TongTien
            };
            vm.Shipping = 0;
            vm.Total = vm.SubTotal + vm.Shipping;

            return View(vm);
        }

        // POST /checkout/place-order
        [HttpPost("/checkout/place-order")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutVM model)
        {
            var cart = HttpContext.GetCart();

            if (cart == null || cart.Items == null || !cart.Items.Any())
            {
                TempData["OrderError"] = "Giỏ hàng đang trống.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                model.Items = cart.Items;
                model.SubTotal = cart.TongTien;
                model.Shipping = 0;
                model.Total = model.SubTotal + model.Shipping;
                return View("Index", model);
            }

            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var accountId = AccountId;
                var order = new DonHang
                {
                    MaNguoiDung = accountId,
                    HoTen = model.HoTen,
                    DienThoai = model.DienThoai,
                    DiaChi = model.DiaChi,
                    GhiChu = model.GhiChu,
                    PhuongThucThanhToan = "COD",

                    TongTien = cart.TongTien,
                    NgayTao = DateTime.Now,
                    MaDon = $"DH{DateTime.Now:yyyyMMddHHmmssfff}",
                    ChiTietDonHangs = new List<ChiTietDonHang>()
                };

                foreach (var i in cart.Items)
                {
                    order.ChiTietDonHangs.Add(new ChiTietDonHang
                    {
                        SanPhamId = i.ProductId,
                        SoLuong = i.SoLuong,
                        DonGia = i.GiaBan
                    });
                }

                _db.DonHangs.Add(order);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                HttpContext.SaveCart(new CartVM());
                return RedirectToAction(nameof(Success), new { id = order.DonHangId });
            }
            catch
            {
                await tx.RollbackAsync();

                TempData["OrderError"] = "Có lỗi khi lưu đơn hàng. Vui lòng thử lại!";

                model.Items = cart.Items;
                model.SubTotal = cart.TongTien;
                model.Shipping = 0;
                model.Total = model.SubTotal + model.Shipping;
                return View("Index", model);
            }
        }

        // GET /checkout/success/{id}
   
        [HttpGet("/checkout/success/{id:int}")]
        public async Task<IActionResult> Success(int id)
        {
            var order = await _db.GetOrderForAccountAsync(AccountId, id);

            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
