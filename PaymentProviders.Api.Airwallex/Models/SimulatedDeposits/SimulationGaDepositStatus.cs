namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of the transaction.</summary>
public static class SimulationGaDepositStatus
{
    public const string Pending = "PENDING";

    public const string Rejected = "REJECTED";

    public const string Settled = "SETTLED";
}
