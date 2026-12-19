using OrchardTech.Models;
using OrchardTech.Models.ViewModels;
using OrchardTech.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace OrchardTech.Controllers
{
    public class CartController : Controller
    {
        private readonly OrchardTechContext _db;
        public CartController(OrchardTechContext db) => _db = db;

        // ===================== Trang giỏ hàng =====================
        [HttpGet("/cart")]
        public IActionResult Index()
        {
            return View(HttpContext.GetCart());
        }

        // ===================== Thêm sản phẩm =====================
        [HttpPost("/cart/add/{id:int}")]
        public async Task<IActionResult> Add(int id, int qty = 1, string? returnUrl = null)
        {
            if (qty < 1) qty = 1;

            // Lấy thông tin sản phẩm
            var p = await _db.SanPhams
                .AsNoTracking()
                .Where(x => x.SanPhamId == id)
                .Select(x => new
                {
                    x.SanPhamId,
                    x.Ten,
                    x.HinhAnh,
                    x.GiaBan
                })
                .FirstOrDefaultAsync();

            if (p == null)
                return NotFound("Không tìm thấy sản phẩm.");

            // Lấy giỏ hiện tại từ Session
            var cart = HttpContext.GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == id);

            if (item == null)
            {
                cart.Items.Add(new CartItemVM
                {
                    ProductId = p.SanPhamId,
                    Ten = p.Ten,
                    HinhAnh = p.HinhAnh,
                    GiaBan = p.GiaBan,
                    SoLuong = qty
                });
            }
            else
            {
                item.SoLuong += qty;
            }

            HttpContext.SaveCart(cart);
            const string message = "Đã thêm sản phẩm vào giỏ hàng.";
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { success = true, count = cart.TongSoLuong, message });

            TempData["Toast"] = message;
            if (Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index");
        }

        // ===================== Cập nhật số lượng =====================
        [HttpPost("/cart/update/{id:int}")]
        public IActionResult Update(int id, int qty = 1)
        {
            var cart = HttpContext.GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == id);

            if (item != null)
            {
                item.SoLuong = Math.Max(1, qty);
                HttpContext.SaveCart(cart);
                TempData["Toast"] = "Đã cập nhật số lượng.";
            }

            return RedirectToAction("Index");
        }

        // ===================== Xoá sản phẩm =====================
        [HttpPost("/cart/remove/{id:int}")]
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.GetCart();
            if (cart.Items.RemoveAll(i => i.ProductId == id) > 0)
            {
                HttpContext.SaveCart(cart);
                TempData["Toast"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            }
            return RedirectToAction("Index");
        }

        // ===================== Xoá toàn bộ giỏ =====================
        [HttpPost("/cart/clear")]
        public IActionResult Clear()
        {
            HttpContext.SaveCart(new CartVM());
            TempData["Toast"] = "Đã xóa toàn bộ giỏ hàng.";
            return RedirectToAction("Index");
        }

        // ===================== Đếm sản phẩm trong giỏ (cho badge 🛒) =====================
        [HttpGet("/cart/count")]
        public IActionResult Count()
        {
            return Content(HttpContext.GetCart().TongSoLuong.ToString());
        }
    }
}
