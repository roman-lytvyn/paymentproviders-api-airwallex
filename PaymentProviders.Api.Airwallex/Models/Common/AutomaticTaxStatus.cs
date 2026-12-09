namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The automatic tax status of this checkout.</summary>
public static class AutomaticTaxStatus
{
    /// <summary>The automatic tax is applied.</summary>
    public const string Applied = "APPLIED";

    /// <summary>Automatic tax calculation isn't supported in the customer's location.</summary>
    public const string LocationNotSupported = "LOCATION_NOT_SUPPORTED";

    /// <summary>The merchant isn't registered to collect tax in the customer's location.</summary>
    public const string LocationNotRegisteredByMerchant = "LOCATION_NOT_REGISTERED_BY_MERCHANT";

    /// <summary>The customer address was insufficient or invalid to determine the correct tax.</summary>
    public const string AddressIncomplete = "ADDRESS_INCOMPLETE";

    /// <summary>The automatic tax is disabled.</summary>
    public const string Disabled = "DISABLED";
}
