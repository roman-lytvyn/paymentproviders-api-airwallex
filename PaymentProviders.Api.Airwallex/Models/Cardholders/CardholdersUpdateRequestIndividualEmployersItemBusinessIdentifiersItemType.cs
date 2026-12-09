namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of business registration number, depending on what's applicable to the country the business is registered in.</summary>
public static class CardholdersUpdateRequestIndividualEmployersItemBusinessIdentifiersItemType
{
    public const string Brn = "BRN";

    public const string Ein = "EIN";

    public const string Ssn = "SSN";

    public const string Vat = "VAT";
}
