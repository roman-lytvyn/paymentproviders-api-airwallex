using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsUpdateRequest
{
    /// <summary>Additional info for the transaction.</summary>
    [JsonProperty("additional_info")]
    public PaymentIntentsUpdateRequestAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Payment amount. This is the order amount you would like to charge your customer. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The unique identifier of the conversion quote to be applied to the intent.</summary>
    [JsonProperty("conversion_quote_id")]
    public string? ConversionQuoteId { get; set; }

    /// <summary>Payment currency. Please refer to supported currencies.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Details of the customer making a payment for this Payment Intent. When <c>customer_id</c> is provided in the request you must leave this object empty unless you want to provide <c>additional_info</c> related to the customer for this payment.</summary>
    [JsonProperty("customer")]
    public PaymentIntentsUpdateRequestCustomer? Customer { get; set; }

    /// <summary>The unique identifier of the customer making a payment for this Payment Intent. This field is required if the Payment Intent is created for recurring payments. Leave this field empty if the customer is unknown (guest checkout) or if the customer details are provided via the customer object. If only <c>additional_info</c> is provided in the customer object for the Payment Intent, you can still include <c>customer_id</c> in the request.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Descriptor that will display to the customer. Maximum length is 32.</summary>
    [JsonProperty("descriptor")]
    public string? Descriptor { get; set; }

    /// <summary>The order unique identifier created in merchant's order system that corresponds to this Payment Intent. Maximum length is 64.</summary>
    [JsonProperty("merchant_order_id")]
    public string? MerchantOrderId { get; set; }

    /// <summary>URL of the merchant's website where the customer is completing the transaction.</summary>
    [JsonProperty("merchant_website_url")]
    public string? MerchantWebsiteUrl { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Payment Intent. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Purchase order related to the Payment Intent.</summary>
    [JsonProperty("order")]
    public PaymentIntentsUpdateRequestOrder? Order { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The web page URL or application scheme URI to redirect the customer after payment authentication.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }
}
