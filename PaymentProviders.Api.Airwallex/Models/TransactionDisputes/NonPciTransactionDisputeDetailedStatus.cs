namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The detailed status of the dispute life cycle between Airwallex and the card scheme.</summary>
public static class NonPciTransactionDisputeDetailedStatus
{
    public const string DisputeFiled = "DISPUTE_FILED";

    public const string PreArbReceived = "PRE_ARB_RECEIVED";

    public const string PreArbDeclinedByIssuer = "PRE_ARB_DECLINED_BY_ISSUER";

    public const string ArbitrationReceived = "ARBITRATION_RECEIVED";

    public const string DisputeDeclined = "DISPUTE_DECLINED";

    public const string PreArbDelivered = "PRE_ARB_DELIVERED";

    public const string PreArbDeclinedByAcquirer = "PRE_ARB_DECLINED_BY_ACQUIRER";

    public const string ArbDelivered = "ARB_DELIVERED";

    public const string Won = "WON";

    public const string Lost = "LOST";
}
