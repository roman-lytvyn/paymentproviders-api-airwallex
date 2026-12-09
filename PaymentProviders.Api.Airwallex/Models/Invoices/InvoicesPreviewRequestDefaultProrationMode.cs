namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Default proration treatment for Subscription Item changes. Only applicable when <c>subscription_id</c> is provided. Defaults to <c>PRORATED</c>.</summary>
public static class InvoicesPreviewRequestDefaultProrationMode
{
    /// <summary>Does not issue any credit for the Subscription's unused time, only charges the new fee from the next billing cycle.</summary>
    public const string None = "NONE";

    /// <summary>Calculates and applies the proration on both credit and fee for the Subscription's unused time.</summary>
    public const string Prorated = "PRORATED";

    /// <summary>Credits the full remaining creditable amount of the old items for the current billing cycle, and charges the full amount of the new items for the current billing cycle.</summary>
    public const string All = "ALL";
}
