namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Specifies how to handle billing when updating the subscription. Defaults to <c>DEFER_CHARGE_AND_KEEP_CYCLE</c>.</summary>
public static class SubscriptionsUpdateRequestBillingAction
{
    /// <summary>Prorated in-advance fees are applied to the next upcoming invoice. In-arrears fees are still billed on its original billing date. Keep the current billing cycle anchor unchanged.</summary>
    public const string DeferChargeAndKeepCycle = "DEFER_CHARGE_AND_KEEP_CYCLE";

    /// <summary>A one-time adjustment invoice is generated and attempted for payment upon the subscription update. Keep the current billing cycle anchor unchanged.</summary>
    public const string ImmediateChargeAndKeepCycle = "IMMEDIATE_CHARGE_AND_KEEP_CYCLE";

    /// <summary>Resets the subscription's <c>billing_cycle_anchor_at</c> to the time of update request. After you reset the billing cycle anchor, the subscription immediately sends an invoice for prorations. The upcoming billing cycles will be aligned on the new billing cycle anchor.</summary>
    public const string ImmediateChargeAndResetCycle = "IMMEDIATE_CHARGE_AND_RESET_CYCLE";
}
