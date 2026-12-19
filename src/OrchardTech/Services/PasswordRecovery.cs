using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Threading.Channels;
using OrchardTech.Models;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace OrchardTech.Services;

public sealed class PasswordRecovery(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    IWebHostEnvironment environment,
    ILogger<PasswordRecovery> logger) : BackgroundService
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(30);

    private readonly Channel<string> _requests = Channel.CreateBounded<string>(
        new BoundedChannelOptions(128) { SingleReader = true });

    public bool Queue(string email) => _requests.Writer.TryWrite(email);

    public static string? HashToken(string? token)
    {
        if (token?.Length != 43)
            return null;

        try
        {
            return Convert.ToHexString(SHA256.HashData(WebEncoders.Base64UrlDecode(token)));
        }
        catch (FormatException)
        {
            return null;
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var email in _requests.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await DeliverAsync(email, stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Không thể gửi thư đặt lại mật khẩu.");
            }
        }
    }

    private async Task DeliverAsync(string email, CancellationToken cancellationToken)
    {
        var settings = configuration.GetSection("PasswordRecovery");
        var baseUrl = settings["BaseUrl"] ?? (environment.IsDevelopment() ? "http://localhost:5041" : null);
        var smtpHost = settings["SmtpHost"];
        var usePickup = environment.IsDevelopment() && string.IsNullOrWhiteSpace(smtpHost);
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var origin) ||
            origin.Query.Length != 0 || origin.Fragment.Length != 0 || origin.UserInfo.Length != 0 ||
            (origin.Scheme != Uri.UriSchemeHttps && !(environment.IsDevelopment() && origin.IsLoopback && origin.Scheme == Uri.UriSchemeHttp)) ||
            (!usePickup && (string.IsNullOrWhiteSpace(smtpHost) || string.IsNullOrWhiteSpace(settings["From"]))))
        {
            logger.LogWarning("Dịch vụ gửi thư khôi phục chưa được cấu hình.");
            return;
        }

        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OrchardTechContext>();
        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var tokenHash = HashToken(token)!;
        var expiresAt = DateTime.UtcNow.Add(TokenLifetime);
        var recentRequestCutoff = expiresAt.AddMinutes(-1);

        var changed = await db.NguoiDungs
            .Where(account => account.TrangThai && account.Email == email &&
                (account.ResetTokenExpiresAt == null || account.ResetTokenExpiresAt <= recentRequestCutoff))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(account => account.ResetTokenHash, tokenHash)
                .SetProperty(account => account.ResetTokenExpiresAt, expiresAt), cancellationToken);
        if (changed == 0)
            return;

        try
        {
            var resetUrl = origin.AbsoluteUri.TrimEnd('/') + "/account/reset-password?token=" + token;
            using var message = new MailMessage(settings["From"] ?? "support@orchardtech.test", email)
            {
                Subject = "Đặt lại mật khẩu Orchard Tech",
                Body = $"Mở liên kết sau để đặt lại mật khẩu Orchard Tech:\n\n{resetUrl}\n\nLiên kết có hiệu lực trong 30 phút và chỉ dùng được một lần. Nếu bạn không yêu cầu, hãy bỏ qua email này."
            };
            using var smtp = usePickup ? CreatePickupClient(settings["PickupDirectory"]) : new SmtpClient(
                smtpHost!, settings.GetValue("SmtpPort", 587)) { EnableSsl = true };
            if (!usePickup && !string.IsNullOrWhiteSpace(settings["SmtpUsername"]))
                smtp.Credentials = new NetworkCredential(settings["SmtpUsername"], settings["SmtpPassword"]);

            await smtp.SendMailAsync(message, cancellationToken);
        }
        catch
        {
            await db.NguoiDungs.Where(account => account.Email == email && account.ResetTokenHash == tokenHash)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(account => account.ResetTokenHash, (string?)null)
                    .SetProperty(account => account.ResetTokenExpiresAt, (DateTime?)null), CancellationToken.None);
            throw;
        }
    }

    private static SmtpClient CreatePickupClient(string? directory)
    {
        var path = Path.GetFullPath(directory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrchardTechDev", "mail"));
        Directory.CreateDirectory(path);
        return new SmtpClient
        {
            DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
            PickupDirectoryLocation = path
        };
    }
}
