namespace ScrapX.Common;

public static class Roles
{
    public const string Customer = "Customer";
    public const string Shop = "Shop";
    public const string Yard = "Yard";
    public const string LargeYard = "LargeYard";
    public const string Admin = "Admin";

    /// <summary>Roles a user may choose during public self-registration.</summary>
    public static readonly string[] SelfRegistration = [Customer, Shop, Yard, LargeYard];
}