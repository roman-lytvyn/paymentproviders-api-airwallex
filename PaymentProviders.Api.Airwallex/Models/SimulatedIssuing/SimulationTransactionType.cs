namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The card transaction event type.</summary>
public static class SimulationTransactionType
{
    public const string Authorization = "AUTHORIZATION";

    public const string Clearing = "CLEARING";

    public const string ReversalAuth = "REVERSAL_AUTH";
}
