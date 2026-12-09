namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of business registration number, depending on what's applicable to the country the business is registered in.</summary>
public static class AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessIdentifiersItemType
{
    /// <summary>Business Registration Number</summary>
    public const string Brn = "BRN";

    /// <summary>Employer Identification Number</summary>
    public const string Ein = "EIN";

    /// <summary>Social Security Number</summary>
    public const string Ssn = "SSN";

    /// <summary>Value Added Tax Number</summary>
    public const string Vat = "VAT";
}
