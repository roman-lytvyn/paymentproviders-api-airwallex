namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Types of transactions where the merchant is allowed to initiate payments because it is a customary, legitimate need of the merchant’s industry. Only applicable for merchant-initiated transactions.</summary>
public static class PaymentIntentsCreateRequestPaymentMethodOptionsCardMerchantTriggerReason
{
    public const string DelayedCharges = "delayed_charges";

    public const string IncrementalAuthorization = "incremental_authorization";

    public const string NoShow = "no_show";

    public const string PartialShipment = "partial_shipment";

    public const string Reauthorization = "reauthorization";

    public const string Resubmission = "resubmission";
}
