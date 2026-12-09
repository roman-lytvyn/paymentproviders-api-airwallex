namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Specifies how to handle credit and fee prorations for the Subscription Item. This field overrides the <c>default_proration_mode</c> provided in the update request. Defaults to <c>PRORATED</c>.</summary>
public static class SubscriptionsUpdateRequestItemsItemProrationMode
{
    /// <summary>Does not issue any credit for the Subscription's unused time, only charges the new fee from the next billing cycle.</summary>
    public const string None = "NONE";

    /// <summary>Calculates and applies the proration on both credit and fee for the Subscription's unused time.</summary>
    public const string Prorated = "PRORATED";

    /// <summary>Credits the full remaining creditable amount of the old items for the current billing cycle, and charges the full amount of the new items for the current billing cycle.</summary>
    public const string All = "ALL";

    /// <summary>Uses merchant-specified charge and credit amounts instead of calculating prorated amounts automatically.</summary>
    public const string Custom = "CUSTOM";
}
