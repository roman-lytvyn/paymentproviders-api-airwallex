using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ChallengeDetails
{
    /// <summary>The method used to challenge the dispute. Possible values: - AI_DISPUTE_AUTOMATION: Challenge via AI Dispute Automation - Applicable when Payment Dispute stage is <c>CHARGEBACK</c> and AI Dispute Automation status is <c>AVAILABLE</c> - STANDARD: Challenge via standard flow Default to <c>STANDARD</c> if not provided.</summary>
    [JsonProperty("challenge_method")]
    public string? ChallengeMethod { get; set; }

    /// <summary>The time when the user challenges Payment Dispute.</summary>
    [JsonProperty("challenged_at")]
    public string? ChallengedAt { get; set; }

    /// <summary>User unique identifier of person/system challenges Payment Dispute.</summary>
    [JsonProperty("challenged_by")]
    public string? ChallengedBy { get; set; }

    /// <summary>Customer information.</summary>
    [JsonProperty("customer_info")]
    public CustomerInformation? CustomerInfo { get; set; }

    /// <summary>The delivery information.</summary>
    [JsonProperty("delivery_info")]
    public DeliveryInformation? DeliveryInfo { get; set; }

    /// <summary>The evidence submitted when challenge_method is <c>AI_DISPUTE_AUTOMATION</c>.</summary>
    [JsonProperty("evidence")]
    public AiDisputeEvidence? Evidence { get; set; }

    /// <summary>The order information. Applicable when the stage is <c>RFI</c>.</summary>
    [JsonProperty("order_info")]
    public OrderInformation? OrderInfo { get; set; }

    /// <summary>The description of product.</summary>
    [JsonProperty("product_description")]
    public string? ProductDescription { get; set; }

    /// <summary>The type of Product.</summary>
    [JsonProperty("product_type")]
    public string? ProductType { get; set; }

    /// <summary>The reason why the merchant challenges the dispute. Possible values: - CUSTOMER_WITHDRAWN: The customer withdrew the dispute - CUSTOMER_REFUNDED: The customer has already been refunded - PRODUCT_RECEIVED: The customer has already received / will receive the product or service - PURCHASE_HISTORY: The customer has a purchasing history with me - NOT_ENTITLED: The customer is not entitled to refund - SEPARATE_PRODUCT: The customer purchased separate products or services - AUTHENTIC_PRODUCT: The product is not damaged, defective or counterfeit - OTHER_REASONS: Other reasons for challenging.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Explanation of why refund is refused.</summary>
    [JsonProperty("refund_refusal_reason")]
    public string? RefundRefusalReason { get; set; }

    /// <summary>Merchant information.</summary>
    [JsonProperty("seller_info")]
    public SellerInformation? SellerInfo { get; set; }

    /// <summary>The stage when evidence is submitted. Possible values: <c>RFI</c>, <c>PRE_CHARGEBACK</c>, <c>CHARGEBACK</c>.</summary>
    [JsonProperty("stage")]
    public string? Stage { get; set; }

    /// <summary>The file unique identifiers of support documents.</summary>
    [JsonProperty("supporting_documents")]
    public SupportingDocuments? SupportingDocuments { get; set; }
}
