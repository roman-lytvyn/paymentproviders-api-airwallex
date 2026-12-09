using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional information related to the dispute, such as relevant dates.</summary>
public class TransactionDisputesUpdateRequestAdditionalInfo
{
    /// <summary>The date on which the cardholder actually received the goods or service. Strongly recommended to set this field when dispute reason is GOODS_SERVICE_NOT_AS_DESCRIBED or GOODS_DAMAGED.</summary>
    [JsonProperty("actual_delivery_date")]
    public string? ActualDeliveryDate { get; set; }

    /// <summary>The date on which the cardholder attempted to return the goods or service. Strongly recommended to set this field when dispute reason is GOODS_SERVICE_NOT_AS_DESCRIBED or GOODS_DAMAGED.</summary>
    [JsonProperty("attempted_return_date")]
    public string? AttemptedReturnDate { get; set; }

    /// <summary>The date on which the cardholder withdrew permission for the card charge (e.g. cancelled a subscription or recurring payment). Strongly recommended to set this field when dispute reason is RECURRING_CANCELED.</summary>
    [JsonProperty("card_charge_permission_withdrawn_date")]
    public string? CardChargePermissionWithdrawnDate { get; set; }

    /// <summary>The date by which the cardholder expected to receive the goods or service. Strongly recommended to set this field when dispute reason is GOODS_SERVICE_NOT_RECEIVED or GOODS_SERVICE_CANCELED.</summary>
    [JsonProperty("expected_delivery_date")]
    public string? ExpectedDeliveryDate { get; set; }

    /// <summary>The date on which the goods, service, or reservation was cancelled. Strongly recommended to set this field when dispute reason is GOODS_SERVICE_CANCELED.</summary>
    [JsonProperty("order_cancellation_date")]
    public string? OrderCancellationDate { get; set; }

    /// <summary>The date on which the cardholder returned the goods or service. Strongly recommended to set this field when dispute reason is GOODS_SERVICE_NOT_AS_DESCRIBED or GOODS_DAMAGED.</summary>
    [JsonProperty("returned_date")]
    public string? ReturnedDate { get; set; }
}
