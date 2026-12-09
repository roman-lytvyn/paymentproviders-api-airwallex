namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>By default, how to handle credit and fee prorations for all Subscription Item changes. Defaults to <c>PRORATED</c>.</summary>
public static class SubscriptionsUpdateRequestDefaultProrationMode
{
    /// <summary>Does not issue any credit for the Subscription's unused time, only charges the new fee from the next billing cycle.</summary>
    public const string None = "NONE";

    /// <summary>Calculates and applies the proration on both credit and fee for the Subscription's unused time.</summary>
    public const string Prorated = "PRORATED";

    /// <summary>Credits the full remaining creditable amount of the old items for the current billing cycle, and charges the full amount of the new items for the current billing cycle.</summary>
    public const string All = "ALL";
}
