namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The processing result of the card transaction event.</summary>
public static class SimulationTransactionProcessResult
{
    public const string Approved = "APPROVED";

    public const string Declined = "DECLINED";
}
