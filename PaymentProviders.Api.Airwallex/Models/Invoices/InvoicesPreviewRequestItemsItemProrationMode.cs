namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Proration treatment for this item, overriding <c>default_proration_mode</c>. Only applicable when <c>subscription_id</c> is provided.</summary>
public static class InvoicesPreviewRequestItemsItemProrationMode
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
