using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class TransactionDisputesCreateRequest
{
    /// <summary>Additional information for the dispute.</summary>
    [JsonProperty("additional_info")]
    public TransactionDisputesCreateRequestAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>The amount to be disputed. If not specified, the dispute will take the billing amount as the dispute amount. If specified, the specified amount is used as the dispute amount for partial dispute. The specified amount cannot be larger than the billing amount. Note: The dispute currency is always in the billing currency of the transaction.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The unique identifier for the card transaction event to be disputed.</summary>
    [JsonProperty("card_transaction_event_id")]
    public string? CardTransactionEventId { get; set; }

    /// <summary>A list of file id that contains the evidence for the dispute. The file id can be retrieved after uploading the supporting document via POST Upload a file.</summary>
    [JsonProperty("evidence_files")]
    public List<string>? EvidenceFiles { get; set; }

    /// <summary>The explanation on why the cardholder is disputing the transaction can be provided here.</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>The reason for raising the dispute. It can be one of: <c>SUSPECTED_FRAUD</c>, <c>UNAUTHORIZED_TRANSACTION</c>, <c>DUPLICATED_TRANSACTION</c>, <c>PAID_BY_OTHER_MEANS</c>, <c>GOODS_SERVICE_NOT_AS_DESCRIBED</c>, <c>GOODS_DAMAGED</c>, <c>GOODS_SERVICE_NOT_RECEVIED</c>, <c>REFUND_UNPROCESSED</c>, <c>GOODS_SERVICE_CANCELED</c>, <c>RECURRING_CANCELED</c>, <c>OTHER</c>. Learn more about the dispute reasons.</summary>
    /// <seealso cref="Reason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>A value can be added for your internal reference. Maximum 20 characters.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
