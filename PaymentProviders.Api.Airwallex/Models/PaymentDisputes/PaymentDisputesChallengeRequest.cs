using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentDisputesChallengeRequest
{
    /// <summary>The method used to challenge the dispute. Possible values: - AI_DISPUTE_AUTOMATION: Challenge using AI Dispute Automation - Applicable when Payment Dispute stage is <c>CHARGEBACK</c> and AI Dispute Automation status is <c>AVAILABLE</c> - STANDARD: Challenge using standard flow Default to <c>STANDARD</c> if not provided.</summary>
    [JsonProperty("challenge_method")]
    public string? ChallengeMethod { get; set; }

    /// <summary>User unique identifier of person/system challenges Payment Dispute.</summary>
    [JsonProperty("challenged_by")]
    public string? ChallengedBy { get; set; }

    /// <summary>Customer information. Applicable when Payment Dispute stage is <c>CHARGEBACK</c>.</summary>
    [JsonProperty("customer_info")]
    public PaymentDisputesChallengeRequestCustomerInfo? CustomerInfo { get; set; }

    /// <summary>The delivery information of goods or services.</summary>
    [JsonProperty("delivery_info")]
    public PaymentDisputesChallengeRequestDeliveryInfo? DeliveryInfo { get; set; }

    /// <summary>The additional description of the Payment Dispute. Deprecated. Use <c>supporting_documents.documents.description</c> instead.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The defense information when a Payment Dispute is raised due to a duplicate charge.</summary>
    [JsonProperty("duplicate_charge_info")]
    public PaymentDisputesChallengeRequestDuplicateChargeInfo? DuplicateChargeInfo { get; set; }

    /// <summary>Evidence required when challenge_method is set to <c>AI_DISPUTE_AUTOMATION</c>.</summary>
    [JsonProperty("evidence")]
    public PaymentDisputesChallengeRequestEvidence? Evidence { get; set; }

    /// <summary>The order information. Applicable when Payment Dispute stage is <c>RFI</c>.</summary>
    [JsonProperty("order_info")]
    public PaymentDisputesChallengeRequestOrderInfo? OrderInfo { get; set; }

    /// <summary>The description of the product. Applicable when the Payment Dispute stage is <c>CHARGEBACK</c>.</summary>
    [JsonProperty("product_description")]
    public string? ProductDescription { get; set; }

    /// <summary>The type of the product. Possible values: <c>PHYSICAL_GOODS</c>, <c>DIGITAL_PRODUCT_OR_SERVICE</c>, <c>OFFLINE_SERVICE</c>, <c>TRAVEL</c>, <c>RESERVE_OR_BOOKING</c>, <c>OTHERS</c>. Required when the Payment Dispute stage is <c>CHARGEBACK</c>.</summary>
    [JsonProperty("product_type")]
    public string? ProductType { get; set; }

    /// <summary>The reason why the merchant challenges the dispute. Possible values: - CUSTOMER_WITHDRAWN: The customer withdrew the dispute - CUSTOMER_REFUNDED: The customer has already been refunded - PRODUCT_RECEIVED: The customer has already received / will receive the product or service - PURCHASE_HISTORY: The customer has a purchasing history with me - NOT_ENTITLED: The customer is not entitled to refund - SEPARATE_PRODUCT: The customer purchased separate products or services - AUTHENTIC_PRODUCT: The product is not damaged, defective or counterfeit - OTHER_REASONS: Other reasons for challenging.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Explanation of why refund is refused. Applicable when Payment Dispute stage is <c>CHARGEBACK</c>.</summary>
    [JsonProperty("refund_refusal_reason")]
    public string? RefundRefusalReason { get; set; }

    /// <summary>Unique request identifier specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Seller information. Applicable when Payment Dispute stage is <c>RFI</c>.</summary>
    [JsonProperty("seller_info")]
    public PaymentDisputesChallengeRequestSellerInfo? SellerInfo { get; set; }

    /// <summary>The file unique identifiers of support documents.</summary>
    [JsonProperty("supporting_documents")]
    public PaymentDisputesChallengeRequestSupportingDocuments? SupportingDocuments { get; set; }
}
