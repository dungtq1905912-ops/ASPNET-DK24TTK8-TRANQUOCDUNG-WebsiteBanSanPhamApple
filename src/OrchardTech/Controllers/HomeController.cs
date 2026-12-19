using OrchardTech.Models;
using OrchardTech.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class HomeController : Controller
{
    private readonly OrchardTechContext _db;
    public HomeController(OrchardTechContext db) => _db = db;
    public async Task<IActionResult> Search(string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return View(new List<ProductCardVM>());
        }

        keyword = keyword.Trim();
        var products = await _db.SanPhams.AsNoTracking()
            .Where(p => p.Ten.Contains(keyword))
            .OrderByDescending(p => p.NgayTao)
            .Select(p => new ProductCardVM
            {
                Id = p.SanPhamId,
                Ten = p.Ten,
                GiaBan = p.GiaBan,
                HinhAnh = p.HinhAnh
            })
            .ToListAsync();

        ViewBag.Keyword = keyword;

        return View(products);
    }

    [Route("/Home/Privacy")]
    public IActionResult Privacy() => View();

    [Route("/Home/Error")]
    public IActionResult Error() => View(new ErrorViewModel());

    [Route("/Home/Status")]
    public IActionResult Status(int code) => View("Error", new ErrorViewModel
    {
        Message = code switch
        {
            400 => "Yêu cầu không hợp lệ. Vui lòng tải lại trang và thử lại.",
            401 => "Vui lòng đăng nhập để tiếp tục.",
            403 => "Bạn không có quyền truy cập trang này.",
            404 => "Không tìm thấy trang bạn yêu cầu.",
            405 => "Trang này không hỗ trợ yêu cầu vừa gửi.",
            _ => "Không thể xử lý yêu cầu. Vui lòng thử lại sau."
        }
    });

    public async Task<IActionResult> Index()
    {
        // Lấy toàn bộ danh mục cần dùng trước
        var categories = await _db.DanhMucs
            .Where(d => d.Ten == "iPhone" || d.Ten == "IPHONE" ||
                        d.Ten == "Macbook" || d.Ten == "MACBOOK" || d.Ten == "Mac" ||
                        d.Ten == "iPad" || d.Ten == "IPAD")
            .Select(d => new { d.DanhMucId, d.Ten })
            .ToListAsync();

        int? iphoneId = categories.FirstOrDefault(x => x.Ten.Equals("iPhone", StringComparison.OrdinalIgnoreCase))?.DanhMucId;
        int? macbookId = categories.FirstOrDefault(x => x.Ten.Equals("Macbook", StringComparison.OrdinalIgnoreCase) || x.Ten.Equals("Mac", StringComparison.OrdinalIgnoreCase))?.DanhMucId;
        int? ipadId = categories.FirstOrDefault(x => x.Ten.Equals("iPad", StringComparison.OrdinalIgnoreCase))?.DanhMucId;

       
        async Task<List<ProductCardVM>> GetProducts(int? cateId)
        {
            if (cateId == null) return new List<ProductCardVM>();

            return await _db.SanPhams
                .Where(p => p.DanhMucId == cateId)
                .OrderByDescending(p => p.NgayTao)
                .Take(8)
                .Select(p => new ProductCardVM
                {
                    Id = p.SanPhamId,
                    Ten = p.Ten,
                    GiaBan = p.GiaBan,
                    HinhAnh = p.HinhAnh
                })
                .ToListAsync();
        }

        // Gán dữ liệu vào ViewModel
        var vm = new HomeIndexVM
        {
            Iphones = await GetProducts(iphoneId),
            Macbooks = await GetProducts(macbookId),
            Ipads = await GetProducts(ipadId)
        };

        return View(vm);
    }
}
