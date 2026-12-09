namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Billing behavior to preview. Only applicable when <c>subscription_id</c> is provided. Defaults to <c>DEFER_CHARGE_AND_KEEP_CYCLE</c>.</summary>
public static class InvoicesPreviewRequestBillingAction
{
    /// <summary>Includes prorated in-advance fees in the next upcoming invoice and retains the current billing cycle anchor. In-arrears fees retain their original billing date.</summary>
    public const string DeferChargeAndKeepCycle = "DEFER_CHARGE_AND_KEEP_CYCLE";

    /// <summary>Previews the immediate adjustment invoice and retains the current billing cycle anchor.</summary>
    public const string ImmediateChargeAndKeepCycle = "IMMEDIATE_CHARGE_AND_KEEP_CYCLE";

    /// <summary>Previews immediate billing with the billing cycle anchor reset for the update. Subsequent billing cycles align with the new anchor.</summary>
    public const string ImmediateChargeAndResetCycle = "IMMEDIATE_CHARGE_AND_RESET_CYCLE";
}
