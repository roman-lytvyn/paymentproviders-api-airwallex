using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentDispute
{
    /// <summary>Further details on why the client is accepting the Payment Dispute event.</summary>
    [JsonProperty("accept_details")]
    public List<AcceptDetails>? AcceptDetails { get; set; }

    /// <summary>The acquirer reference number of original payment.</summary>
    [JsonProperty("acquirer_reference_number")]
    public string? AcquirerReferenceNumber { get; set; }

    /// <summary>Information about AI dispute automation, including recommendation and current status. Applicable only when the stage is <c>CHARGEBACK</c>.</summary>
    [JsonProperty("ai_dispute_automation")]
    public AiDisputeAutomation? AiDisputeAutomation { get; set; }

    /// <summary>Payment Dispute amount.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The card brand of original payment, applicable when payment_method_type is <c>CARD</c>. Possible values: <c>visa</c>, <c>mastercard</c>, <c>maestro</c>, <c>union pay</c>, <c>american express</c>, <c>jcb</c>, <c>diners club international</c> and <c>discover</c>.</summary>
    [JsonProperty("card_brand")]
    public string? CardBrand { get; set; }

    /// <summary>The challenge data submitted at each stage.</summary>
    [JsonProperty("challenge_details")]
    public List<ChallengeDetails>? ChallengeDetails { get; set; }

    /// <summary>Account identifier of the connected account.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>Time at which this Payment Dispute was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Payment Dispute currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The customer unique identifier of original payment.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The customer name of original payment.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>Payment Dispute due date.</summary>
    [JsonProperty("due_at")]
    public string? DueAt { get; set; }

    /// <summary>Payment Dispute unique identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The issuer’s comment on Payment Dispute.</summary>
    [JsonProperty("issuer_comment")]
    public string? IssuerComment { get; set; }

    /// <summary>The issuer’s documents on Payment Dispute.</summary>
    [JsonProperty("issuer_documents")]
    public List<string>? IssuerDocuments { get; set; }

    /// <summary>The order unique identifier of original payment.</summary>
    [JsonProperty("merchant_order_id")]
    public string? MerchantOrderId { get; set; }

    /// <summary>A set of key-value pairs attached to the dispute by the merchant.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Payment Dispute mode. Possible values: <c>ALLOCATION</c>, <c>COLLABORATION</c>, applicable when the stage is <c>CHARGEBACK</c>, <c>PRE_ARBITRATION</c> and <c>ARBITRATION</c>.</summary>
    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <summary>Payment Attempt unique identifier.</summary>
    [JsonProperty("payment_attempt_id")]
    public string? PaymentAttemptId { get; set; }

    /// <summary>Payment Intent unique identifier.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }

    /// <summary>The payment method type of original payment.</summary>
    [JsonProperty("payment_method_type")]
    public string? PaymentMethodType { get; set; }

    /// <summary>Payment Dispute reason.</summary>
    [JsonProperty("reason")]
    public ReasonDetails? Reason { get; set; }

    /// <summary>The Refunds of original payment.</summary>
    [JsonProperty("refunds")]
    public List<RefundDetails>? Refunds { get; set; }

    /// <summary>Payment Dispute stage. Possible values: <c>RFI</c>, <c>PRE_CHARGEBACK</c>, <c>CHARGEBACK</c>, <c>PRE_ARBITRATION</c>, <c>ARBITRATION</c>.</summary>
    [JsonProperty("stage")]
    public string? Stage { get; set; }

    /// <summary>Payment Dispute status. Possible values: - REQUIRES_RESPONSE: In this status, you can decide whether to accept or challenge the Payment Dispute. - Applicable when receive notification from card schemes that Payment Dispute has entered <c>RFI</c>, <c>PRE_CHARGEBACK</c>, <c>CHARGEBACK</c>, or <c>PRE_ARBITRATION</c> stage. - CHALLENGED: In this status, we have informed the issuing bank that you would like to challenge the Payment Dispute. - Applicable when you challenge the Payment Dispute. At <c>PRE_CHARGEBACK</c> stage, the issuing bank will escalate to the chargeback stage in the following days. At <c>RFI</c>, <c>CHARGEBACK</c>, and <c>PRE_ARBITRATION</c> stage, the issuing bank will review your submitted evidence and decide whether to escalate the Payment Dispute or not. - ACCEPTED: In this status the Payment Dispute has been accepted and the payment will be refunded to the shopper. - Applicable when you accept the Payment Dispute at <c>RFI</c>, <c>PRE_CHARGEBACK</c>, <c>CHARGEBACK</c>, and <c>PRE_ARBITRATION</c> stage. - REVERSED: In this status, the Payment Dispute has been reversed by the issuing bank. No further action is required. - Applicable when receive notification from card schemes that Payment Dispute has been reversed at <c>PRE_CHARGEBACK</c>, <c>CHARGEBACK</c>, and <c>PRE_ARBITRATION</c> stage. - WON: In this status, the issuing bank has accepted the response provided, or card schemes have ruled the Payment Dispute decision in your favor. No further action is required. - Applicable at <c>CHARGEBACK</c>, <c>PRE_ARBITRATION</c> and <c>ARBITRATION</c> stage. - LOST: In this status, the issuing bank has not accepted the evidence provided by you, or card schemes have ruled the Payment Dispute decision in Issuer’s favor. No further action is required. - Applicable at <c>PRE_ARBITRATION</c> and <c>ARBITRATION</c> stage. - PENDING_CLOSURE: In this status, the issuing bank has escalated the Payment Dispute to <c>PRE_ARBITRATION</c> stage and Airwallex is reviewing the Payment Dispute. Airwallex will decide whether to accept the Payment Dispute or respond to it on your behalf and may reach out to you for more information. - Applicable at <c>PRE_ARBITRATION</c> stage. - EXPIRED: In this status, the <c>RFI</c> event has expired as you have not responded to the request within 15 days. - Applicable at <c>RFI</c> stage. - PENDING_DECISION: In this status, we have responded to the issuing bank with evidence provided by you. The issuing bank will review your submitted evidence and decide whether to accept the Payment Dispute or not. - Applicable at <c>PRE_ARBITRATION</c> and <c>ARBITRATION</c> stage.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The transaction type of the original transaction. Possible values: <c>PAYMENT</c>, <c>REFUND</c>.</summary>
    [JsonProperty("transaction_type")]
    public string? TransactionType { get; set; }

    /// <summary>Last time at which this Payment Dispute was updated or operated on.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
