using System.Security.Claims;
using System.Threading.RateLimiting;
using OrchardTech.Models;
using OrchardTech.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    var messages = options.ModelBindingMessageProvider;
    messages.SetAttemptedValueIsInvalidAccessor((_, field) => $"Giá trị của trường {field} không hợp lệ.");
    messages.SetUnknownValueIsInvalidAccessor(field => $"Giá trị của trường {field} không hợp lệ.");
    messages.SetValueMustNotBeNullAccessor(_ => "Vui lòng nhập giá trị.");
    messages.SetValueMustBeANumberAccessor(_ => "Vui lòng nhập một số hợp lệ.");
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => "Giá trị đã nhập không hợp lệ.");
    messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Giá trị đã nhập không hợp lệ.");
    messages.SetNonPropertyValueMustBeANumberAccessor(() => "Vui lòng nhập một số hợp lệ.");
});
builder.Services.AddDbContext<OrchardTechContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrchardTechDb")));

builder.Services.AddSingleton<PasswordRecovery>();
builder.Services.AddHostedService(services => services.GetRequiredService<PasswordRecovery>());
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("password-recovery", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1)
        }));
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync("Bạn đã gửi quá nhiều yêu cầu. Vui lòng thử lại sau một phút.", cancellationToken);
    };
});

builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".OrchardTech.Cart";
    options.IdleTimeout = TimeSpan.FromHours(4);
    options.Cookie.HttpOnly = true;
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/account/login";
        options.LogoutPath = "/account/logout";
        options.AccessDeniedPath = "/account/denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Events.OnValidatePrincipal = async context =>
        {
            var id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var version = context.Principal?.FindFirstValue(AccountController.PasswordVersionClaim);
            if (version != null && int.TryParse(id, out var accountId))
            {
                var db = context.HttpContext.RequestServices.GetRequiredService<OrchardTechContext>();
                var role = context.Principal?.FindFirstValue(ClaimTypes.Role);
                var salt = await db.NguoiDungs.Where(x => x.MaNguoiDung == accountId && x.TrangThai && x.VaiTro == role)
                    .Select(x => x.MatKhauSalt).SingleOrDefaultAsync(context.HttpContext.RequestAborted);
                if (salt != null && version == Convert.ToBase64String(salt))
                    return;
            }

            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler("/Home/Error");
app.UseStatusCodePagesWithReExecute("/Home/Status", "?code={0}");
if (!app.Environment.IsDevelopment())
    app.UseHsts();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
