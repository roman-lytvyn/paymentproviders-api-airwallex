using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentLinksUpdateRequest
{
    /// <summary>The payment amount. For Fixed pricing only.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Every payment link requires the shopper to enter their name and email address. Additionally, you can request information for the following fields on each payment link.</summary>
    [JsonProperty("collectable_shopper_info")]
    public PaymentLinksUpdateRequestCollectableShopperInfo? CollectableShopperInfo { get; set; }

    /// <summary>The payment currency. For Fixed pricing only.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The default payment currency from the list of <c>supported_currencies</c>. The shopper can change the payment currency during checkout. For Flexible pricing only.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("default_currency")]
    public string? DefaultCurrency { get; set; }

    /// <summary>The additional description text that appears under the title in the payment checkout page.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Payment Link for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>A reference only visible to the merchant.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>List of supported currencies the shopper may choose from. For Flexible pricing only.</summary>
    [JsonProperty("supported_currencies")]
    public List<string>? SupportedCurrencies { get; set; }

    /// <summary>UI configuration for the payment checkout page.</summary>
    [JsonProperty("ui_options")]
    public PaymentLinksUpdateRequestUiOptions? UiOptions { get; set; }

    /// <summary>The title of the payment link that is displayed in the payment checkout page.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }
}
