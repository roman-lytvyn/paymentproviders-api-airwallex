namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Target next_status of this deposit. Default value is SETTLED.</summary>
public static class SimulatedDepositsCreateRequestStatus
{
    public const string Pending = "PENDING";

    public const string Rejected = "REJECTED";

    public const string Settled = "SETTLED";
}
