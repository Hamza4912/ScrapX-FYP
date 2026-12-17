using System.Security.Claims;

namespace ScrapX.Helpers;

public static class PhoneHelper
{
    // +92300..., 92300..., 0300... sab ko 0300XXXXXXX bana deta hai
    public static bool TryNormalize(string? input, out string phone)
    {
        phone = "";
        if (string.IsNullOrWhiteSpace(input)) return false;

        var digits = new string(input.Where(char.IsDigit).ToArray());
        if (digits.StartsWith("92") && digits.Length == 12)
            digits = "0" + digits[2..];

        if (digits.Length == 11 && digits.StartsWith("03"))
        {
            phone = digits;
            return true;
        }
        return false;
    }
}

public static class ClaimsExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
        => int.Parse(user.FindFirst("sub")?.Value ?? "0");
}