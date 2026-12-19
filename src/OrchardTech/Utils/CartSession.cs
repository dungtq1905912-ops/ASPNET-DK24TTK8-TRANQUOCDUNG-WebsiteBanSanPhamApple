using System.Security.Claims;
using OrchardTech.Models.ViewModels;

namespace OrchardTech.Utils;

public static class CartSession
{
    private const string GuestKey = "CART";

    private static string Key(HttpContext context) =>
        context.User.FindFirstValue(ClaimTypes.NameIdentifier) is string id ? $"CART:{id}" : GuestKey;

    public static CartVM GetCart(this HttpContext context) =>
        context.Session.GetObject<CartVM>(Key(context)) ?? new CartVM();

    public static void SaveCart(this HttpContext context, CartVM cart) =>
        context.Session.SetObject(Key(context), cart);

    public static void TransferGuestCart(this ISession session, int accountId)
    {
        var guest = session.GetObject<CartVM>(GuestKey);
        if (guest == null)
            return;

        var key = $"CART:{accountId}";
        var cart = session.GetObject<CartVM>(key) ?? new CartVM();
        foreach (var item in guest.Items)
        {
            var existing = cart.Items.FirstOrDefault(x => x.ProductId == item.ProductId);
            if (existing == null)
                cart.Items.Add(item);
            else
                existing.SoLuong += item.SoLuong;
        }
        session.SetObject(key, cart);
        session.Remove(GuestKey);
    }
}
