namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of the subscription.</summary>
public static class SubscriptionStatus
{
    public const string Pending = "PENDING";

    public const string InTrial = "IN_TRIAL";

    public const string Active = "ACTIVE";

    public const string Unpaid = "UNPAID";

    public const string Cancelled = "CANCELLED";
}
