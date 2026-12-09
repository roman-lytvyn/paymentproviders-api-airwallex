namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required. Tax unique identifier type.</summary>
public static class AccountsCreateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsPrimaryTaxIdType
{
    public const string Ssn = "SSN";

    public const string Vat = "VAT";

    public const string Itin = "ITIN";

    public const string Others = "OTHERS";
}
