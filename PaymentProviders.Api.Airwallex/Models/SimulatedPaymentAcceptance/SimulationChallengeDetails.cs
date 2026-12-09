using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationChallengeDetails
{
    /// <summary>The time when the user challenges PaymentDispute.</summary>
    [JsonProperty("challenged_at")]
    public string? ChallengedAt { get; set; }

    /// <summary>User unique identifier of person/system challenges PaymentDispute.</summary>
    [JsonProperty("challenged_by")]
    public string? ChallengedBy { get; set; }

    /// <summary>Customer information.</summary>
    [JsonProperty("customer_info")]
    public SimulationCustomerInformation? CustomerInfo { get; set; }

    /// <summary>The delivery information.</summary>
    [JsonProperty("delivery_info")]
    public SimulationDeliveryInformation? DeliveryInfo { get; set; }

    /// <summary>The order information. Applicable when the stage is <c>RFI</c>.</summary>
    [JsonProperty("order_info")]
    public SimulationOrderInformation? OrderInfo { get; set; }

    /// <summary>The description of product.</summary>
    [JsonProperty("product_description")]
    public string? ProductDescription { get; set; }

    /// <summary>The type of Product.</summary>
    [JsonProperty("product_type")]
    public string? ProductType { get; set; }

    /// <summary>The reason why the merchant challenges the dispute. Possible values: - CUSTOMER_WITHDRAWN: The customer withdrew the dispute - CUSTOMER_REFUNDED: The customer has already been refunded - PRODUCT_RECEIVED: The customer has already received / will receive the product or service - NOT_ENTITLED: The customer is not entitled to refund - AUTHENTIC_PRODUCT: The product is not damaged, defective or counterfeit - OTHER_REASONS: Other reasons for challenging.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Explanation of why refund is refused.</summary>
    [JsonProperty("refund_refusal_reason")]
    public string? RefundRefusalReason { get; set; }

    /// <summary>Merchant information.</summary>
    [JsonProperty("seller_info")]
    public SimulationSellerInformation? SellerInfo { get; set; }

    /// <summary>The stage when evidence is submitted.</summary>
    [JsonProperty("stage")]
    public string? Stage { get; set; }

    /// <summary>The file unique identifiers of support documents.</summary>
    [JsonProperty("supporting_documents")]
    public SimulationSupportingDocuments? SupportingDocuments { get; set; }
}
