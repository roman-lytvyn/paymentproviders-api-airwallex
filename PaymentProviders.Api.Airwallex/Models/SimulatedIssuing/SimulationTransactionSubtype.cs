namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The card transaction event subtype.</summary>
public static class SimulationTransactionSubtype
{
    public const string Authorization = "AUTHORIZATION";

    public const string IncrementalAuthorization = "INCREMENTAL_AUTHORIZATION";

    public const string Verification = "VERIFICATION";

    public const string Reversal = "REVERSAL";

    public const string PartialReversal = "PARTIAL_REVERSAL";

    public const string ExpiredAuthorization = "EXPIRED_AUTHORIZATION";

    public const string Clearing = "CLEARING";

    public const string PartialClearing = "PARTIAL_CLEARING";

    public const string ClearingReversal = "CLEARING_REVERSAL";
}
