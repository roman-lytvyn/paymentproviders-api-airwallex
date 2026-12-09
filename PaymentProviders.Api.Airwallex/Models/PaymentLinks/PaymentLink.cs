using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentLink
{
    /// <summary>The payment link’s active status, either <c>true</c> or <c>false</c>.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>The payment amount for Fixed pricing.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Every payment link requires the shopper to enter their name and email address. Additionally, you can request information for the following fields on each payment link.</summary>
    [JsonProperty("collectable_shopper_info")]
    public CollectableShopperInfo? CollectableShopperInfo { get; set; }

    /// <summary>Timestamp in ISO 8601 format when the payment link was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The payment currency for Fixed pricing.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The Customer who is paying for this Payment Link. Only applicable for links with <c>reusable</c> equals to <c>false</c>. This field is required if you want the payer to see the payment methods saved in the previous checkouts.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The default currency for Flexible pricing.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("default_currency")]
    public string? DefaultCurrency { get; set; }

    /// <summary>The additional description text that appears under the title in the payment checkout page.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Payment link expiry timestamp in ISO 8601 format.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>Payment link unique identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Payment Intent unique identifier of the latest payment (if any) successfully paid by your shopper via the payment link.</summary>
    [JsonProperty("latest_successful_payment_intent_id")]
    public string? LatestSuccessfulPaymentIntentId { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Payment Link for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>A reference only visible to the merchant.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Specifies whether the payment link can be used once or multiple times.</summary>
    [JsonProperty("reusable")]
    public bool? Reusable { get; set; }

    /// <summary>Status of the payment link, one of <c>UNPAID</c> or <c>PAID</c>. The payment link transitions from <c>UNPAID</c> to <c>PAID</c> when a payment is received.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The number of Payment Intents successfully paid by your shopper via the payment link.</summary>
    [JsonProperty("successful_payment_intent_count")]
    public long? SuccessfulPaymentIntentCount { get; set; }

    /// <summary>The supported currencies for Flexible pricing.</summary>
    [JsonProperty("supported_currencies")]
    public List<string>? SupportedCurrencies { get; set; }

    /// <summary>UI configuration for the payment checkout page.</summary>
    [JsonProperty("ui_options")]
    public PaymentLinkUiOptions? UiOptions { get; set; }

    /// <summary>The title of the payment link that is displayed in the payment checkout page.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>Timestamp in ISO 8601 format when the payment link was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The payment URL to the checkout page.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
