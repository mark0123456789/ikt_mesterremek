namespace valami_01.Helpers;

public static class OrderRules
{
    public const string Processing = "Processing";
    public const string Shipped = "Shipped";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";

    public static readonly string[] Statuses = { Processing, Shipped, Delivered, Cancelled };
    public static readonly string[] PaymentMethods = { "Card", "Cash", "Bank transfer" };
    public static readonly string[] ShippingMethods = { "Home delivery", "Parcel locker", "Store pickup" };

    /// <summary>Returns the canonical spelling from <paramref name="allowed"/>, or null if the value is not allowed.</summary>
    public static string? Match(string[] allowed, string? value) =>
        allowed.FirstOrDefault(a => string.Equals(a, value?.Trim(), StringComparison.OrdinalIgnoreCase));
}
