namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of the transaction.</summary>
public static class GlobalAccountTransactionStatus
{
    public const string Pending = "PENDING";

    public const string Settled = "SETTLED";

    public const string Rejected = "REJECTED";

    public const string Cancelled = "CANCELLED";
}
