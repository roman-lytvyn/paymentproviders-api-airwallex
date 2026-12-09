namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Indicates whether automatic tax can be applied for this customer based on the customer's current address data and the seller’s tax registration for that jurisdiction.</summary>
public static class CustomerResponseAutomaticTaxEligibility
{
    /// <summary>Customer is in a jurisdiction where the seller is registered, and automatic tax can be applied.</summary>
    public const string Eligible = "ELIGIBLE";

    /// <summary>The customer's jurisdiction can be determined from the current address data, but automatic tax calculation isn't supported there.</summary>
    public const string LocationNotSupported = "LOCATION_NOT_SUPPORTED";

    /// <summary>The customer's jurisdiction can't be determined from the provided address data.</summary>
    public const string AddressIncomplete = "ADDRESS_INCOMPLETE";
}
