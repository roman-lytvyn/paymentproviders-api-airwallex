namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Tax status indicating whether amounts include or exclude tax.</summary>
public static class BillTaxStatus
{
    public const string TaxExclusive = "TAX_EXCLUSIVE";

    public const string TaxInclusive = "TAX_INCLUSIVE";

    public const string Unspecified = "UNSPECIFIED";
}
