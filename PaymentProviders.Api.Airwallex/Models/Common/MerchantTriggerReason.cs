namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Indicate whether the subsequent payments are scheduled. Only applicable when <c>next_triggered_by</c> is <c>merchant</c>. Default: <c>unscheduled</c>.</summary>
public static class MerchantTriggerReason
{
    public const string Installments = "installments";

    public const string Scheduled = "scheduled";

    public const string Unscheduled = "unscheduled";
}
