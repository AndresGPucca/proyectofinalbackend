namespace ManoVecina.API.Services;

public class WhatsAppLinkBuilder
{
    public string BuildLink(string phoneNumber, string message)
    {
        var encoded = Uri.EscapeDataString(message ?? string.Empty);
        phoneNumber = (phoneNumber ?? string.Empty).Replace("+", "").Replace(" ", "");
        return $"https://wa.me/{phoneNumber}?text={encoded}";
    }
}
