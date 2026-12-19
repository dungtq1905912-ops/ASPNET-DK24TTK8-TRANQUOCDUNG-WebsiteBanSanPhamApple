using System.Security.Claims;
using System.Security.Cryptography;
using OrchardTech.Models;
using OrchardTech.Models.ViewModels;
using OrchardTech.Services;
using OrchardTech.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

public class AccountController(OrchardTechContext db, PasswordRecovery recovery) : Controller
{
    public const string PasswordVersionClaim = "PasswordVersion";

    [AllowAnonymous, HttpGet("/account/register")]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = StoreReturnUrl(returnUrl);
        return View(new RegisterVM());
    }

    [AllowAnonymous, ValidateAntiForgeryToken, HttpPost("/account/register")]
    public async Task<IActionResult> Register(RegisterVM vm, string? returnUrl = null)
    {
        returnUrl = StoreReturnUrl(returnUrl);
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(vm);

        if (await db.NguoiDungs.AnyAsync(x => x.Email == vm.Email))
        {
            ModelState.AddModelError(nameof(vm.Email), "Email này đã được sử dụng.");
            return View(vm);
        }

        CreatePasswordHash(vm.Password, out var hash, out var salt);
        db.NguoiDungs.Add(new NguoiDung
        {
            // Cột cũ vẫn bắt buộc và có ràng buộc duy nhất trong cơ sở dữ liệu.
            TenDangNhap = $"kh_{Guid.NewGuid():N}",
            HoTen = vm.FullName.Trim(),
            Email = vm.Email,
            MatKhauHash = hash,
            MatKhauSalt = salt,
            VaiTro = "KhachHang",
            TrangThai = true
        });
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            ModelState.AddModelError(nameof(vm.Email), "Email này đã được sử dụng.");
            return View(vm);
        }

        TempData["Toast"] = "Đã tạo tài khoản. Hãy đăng nhập để tiếp tục.";
        TempData["LoginDestination"] = returnUrl;
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous, HttpGet("/account/login")]
    public IActionResult Login(string? returnUrl = null)
    {
        // Giữ đích quay lại khi cookie xác thực hoặc liên kết cũ gửi kèm ReturnUrl.
        if (Request.QueryString.HasValue)
        {
            TempData["LoginDestination"] = StoreReturnUrl(returnUrl);
            return RedirectToAction(nameof(Login));
        }

        ViewData["ReturnUrl"] = TempData["LoginDestination"] as string;
        return View(new LoginVM());
    }

    [AllowAnonymous, ValidateAntiForgeryToken, HttpPost("/account/login")]
    public async Task<IActionResult> Login(LoginVM vm, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(vm);

        var account = await db.NguoiDungs.AsNoTracking().SingleOrDefaultAsync(
            x => x.Email == vm.Email && x.TrangThai);
        if (account == null || !VerifyPassword(vm.Password, account.MatKhauHash, account.MatKhauSalt))
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View(vm);
        }

        await SignInAccount(account);
        HttpContext.Session.TransferGuestCart(account.MaNguoiDung);

        TempData["Toast"] = "Đăng nhập thành công.";
        return account.VaiTro == "QuanTriVien"
            ? RedirectToAction("Index", "Admin")
            : LocalRedirect(StoreReturnUrl(returnUrl));
    }

    private async Task SignInAccount(NguoiDung account)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, account.MaNguoiDung.ToString()),
            new Claim(ClaimTypes.Name, string.IsNullOrWhiteSpace(account.HoTen) ? account.Email ?? "" : account.HoTen),
            new Claim(ClaimTypes.Role, account.VaiTro),
            new Claim("HoTen", account.HoTen ?? ""),
            new Claim(PasswordVersionClaim, Convert.ToBase64String(account.MatKhauSalt))
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }

    private int AccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [Authorize(Roles = "QuanTriVien"), HttpGet("/admin/profile")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> AdminProfile()
    {
        var account = await db.NguoiDungs.Where(u => u.MaNguoiDung == AccountId)
            .Select(u => new { u.HoTen, u.Email }).SingleAsync();
        ViewData["Email"] = account.Email;
        return View(new AdminProfileVM { HoTen = account.HoTen ?? "" });
    }

    [Authorize(Roles = "QuanTriVien"), HttpPost("/admin/profile"), ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> AdminProfile(AdminProfileVM vm)
    {
        var account = await db.NguoiDungs
            .SingleAsync(u => u.MaNguoiDung == AccountId);
        ViewData["Email"] = account.Email;
        if (!ModelState.IsValid) return View(vm);
        account.HoTen = vm.HoTen.Trim();
        await db.SaveChangesAsync();
        await SignInAccount(account);
        TempData["Toast"] = "Đã lưu hồ sơ quản trị viên.";
        return RedirectToAction(nameof(AdminProfile));
    }

    [Authorize, HttpGet("/account/profile"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Profile()
    {
        var account = await db.NguoiDungs.AsNoTracking()
            .SingleAsync(x => x.MaNguoiDung == AccountId);
        ViewData["Email"] = account.Email;
        return View(new ProfileVM
        {
            HoTen = account.HoTen ?? "",
            Sdt = account.Sdt,
            DiaChi = account.DiaChi
        });
    }

    [Authorize, HttpPost("/account/profile"), ValidateAntiForgeryToken, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Profile(ProfileVM vm)
    {
        var account = await db.NguoiDungs.SingleAsync(x => x.MaNguoiDung == AccountId);
        ViewData["Email"] = account.Email;
        if (!ModelState.IsValid) return View(vm);
        const string duplicatePhone = "Số điện thoại này đã được tài khoản khác sử dụng.";
        if (vm.Sdt != null && await db.NguoiDungs.AnyAsync(k =>
            k.MaNguoiDung != account.MaNguoiDung && k.Sdt == vm.Sdt))
        {
            ModelState.AddModelError(nameof(vm.Sdt), duplicatePhone);
            return View(vm);
        }
        account.HoTen = vm.HoTen.Trim();
        account.Sdt = vm.Sdt;
        account.DiaChi = vm.DiaChi?.Trim();
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 } sql
            && sql.Message.Contains("IX_NguoiDung_Sdt", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(vm.Sdt), duplicatePhone);
            return View(vm);
        }
        await SignInAccount(account);
        TempData["Toast"] = "Đã lưu hồ sơ cá nhân.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize, HttpGet("/account/change-password")]
    public IActionResult ChangePassword() => View(new ChangePasswordVM());

    [Authorize, HttpPost("/account/change-password"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var account = await db.NguoiDungs.SingleAsync(x => x.MaNguoiDung == AccountId);
        if (!VerifyPassword(vm.CurrentPassword, account.MatKhauHash, account.MatKhauSalt))
            ModelState.AddModelError(nameof(vm.CurrentPassword), "Mật khẩu hiện tại chưa đúng.");
        else if (vm.Password == vm.CurrentPassword)
            ModelState.AddModelError(nameof(vm.Password), "Vui lòng chọn mật khẩu khác mật khẩu hiện tại.");
        if (!ModelState.IsValid) return View(vm);

        CreatePasswordHash(vm.Password, out var hash, out var salt);
        account.MatKhauHash = hash;
        account.MatKhauSalt = salt;
        account.ResetTokenHash = null;
        account.ResetTokenExpiresAt = null;
        await db.SaveChangesAsync();
        await SignInAccount(account);
        TempData["Toast"] = "Đã đổi mật khẩu.";
        return RedirectToAction(User.IsInRole("QuanTriVien") ? nameof(AdminProfile) : nameof(Profile));
    }

    [AllowAnonymous, HttpGet("/account/forgot-password")]
    public IActionResult ForgotPassword() => View(new AccountEmailVM());

    [AllowAnonymous, ValidateAntiForgeryToken, EnableRateLimiting("password-recovery")]
    [HttpPost("/account/forgot-password")]
    public IActionResult ForgotPassword(AccountEmailVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);
        if (!recovery.Queue(vm.Email))
        {
            ModelState.AddModelError("", "Hiện chưa thể gửi yêu cầu. Vui lòng thử lại sau.");
            return View(vm);
        }

        return RedirectToAction(nameof(ResetPassword), new { sent = true });
    }

    [AllowAnonymous, HttpGet("/account/reset-password"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ResetPassword(string? token, bool sent = false)
    {
        Response.Headers["Referrer-Policy"] = "no-referrer";
        var hash = PasswordRecovery.HashToken(token);
        if (hash != null && await RecoverableAccount(hash, DateTime.UtcNow).AnyAsync())
            return View(new ResetPasswordVM { Token = token });

        ViewData["RecoveryRequested"] = sent && token == null;
        return View(new ResetPasswordVM());
    }

    [AllowAnonymous, ValidateAntiForgeryToken, EnableRateLimiting("password-recovery")]
    [HttpPost("/account/reset-password"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ResetPassword(ResetPasswordVM vm)
    {
        Response.Headers["Referrer-Policy"] = "no-referrer";
        var hash = PasswordRecovery.HashToken(vm.Token);
        if (hash == null)
            return View(new ResetPasswordVM());

        if (!ModelState.IsValid)
            return await RecoverableAccount(hash, DateTime.UtcNow).AnyAsync() ? View(vm) : View(new ResetPasswordVM());

        CreatePasswordHash(vm.Password, out var hashPassword, out var salt);
        var changed = await RecoverableAccount(hash, DateTime.UtcNow).ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.MatKhauHash, hashPassword)
            .SetProperty(x => x.MatKhauSalt, salt)
            .SetProperty(x => x.ResetTokenHash, (string?)null)
            .SetProperty(x => x.ResetTokenExpiresAt, (DateTime?)null));
        if (changed == 0)
            return View(new ResetPasswordVM());

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["AccountNotice"] = "Đã đặt lại mật khẩu. Hãy đăng nhập bằng mật khẩu mới.";
        return RedirectToAction(nameof(Login));
    }

    [Authorize, ValidateAntiForgeryToken, HttpPost("/account/logout")]
    public async Task<IActionResult> Logout(string? returnUrl = null)
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Toast"] = "Đã đăng xuất.";
        if (Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous, HttpGet("/account/denied")]
    public IActionResult Denied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View("Error", new ErrorViewModel { Message = "Bạn không có quyền truy cập trang này." });
    }

    private IQueryable<NguoiDung> RecoverableAccount(string hash, DateTime now) =>
        db.NguoiDungs.Where(x => x.TrangThai && x.ResetTokenHash == hash && x.ResetTokenExpiresAt > now);

    private string StoreReturnUrl(string? returnUrl)
    {
        if (!Url.IsLocalUrl(returnUrl) || returnUrl.StartsWith("/admin", StringComparison.OrdinalIgnoreCase))
            return Url.Content("~/");

        // Đăng nhập lại sau khi phiên hết hạn phải quay về biểu mẫu GET.
        return returnUrl.StartsWith("/checkout/place-order", StringComparison.OrdinalIgnoreCase)
            ? Url.Action("Index", "Checkout")!
            : returnUrl;
    }

    private static void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
    {
        salt = RandomNumberGenerator.GetBytes(16);
        hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
    }

    private static bool VerifyPassword(string password, byte[] hash, byte[] salt)
    {
        var test = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(hash, test);
    }
}
