using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequest
{
    /// <summary>Additional info for the transaction.</summary>
    [JsonProperty("additional_info")]
    public PaymentIntentsCreateRequestAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Payment amount. This is the order amount you would like to charge your customer. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Airwallex assigned account identifier of the connected entity(another account which is linked with platform). It is to be used by the platform to indicate the connected entity in the transaction where platform is the owner of transaction. Notice: This can not be used with x-on-behalf-of header together.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>Payment currency in 3-letter ISO 4217 currency code. Please refer to supported currencies.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Details of the customer making a payment for this Payment Intent. When <c>customer_id</c> is provided in the request you must leave this object empty unless you want to provide <c>additional_info</c> related to the customer for this payment.</summary>
    [JsonProperty("customer")]
    public PaymentIntentsCreateRequestCustomer? Customer { get; set; }

    /// <summary>The unique identifier of the customer making a payment for this Payment Intent. This field is required if the Payment Intent is created for recurring payments. Leave this field empty if the customer is unknown (guest checkout) or if the customer details are provided via the customer object. If only <c>additional_info</c> is provided in the customer object for the Payment Intent, you can still include <c>customer_id</c> in the request.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Descriptor that will display to the customer. Maximum length is 32.</summary>
    [JsonProperty("descriptor")]
    public string? Descriptor { get; set; }

    /// <summary>Client device information applicable when <c>payment_method</c> is set. It is recommended to provide this data for risk analysis.</summary>
    [JsonProperty("device_data")]
    public PaymentIntentsCreateRequestDeviceData? DeviceData { get; set; }

    /// <summary>Some merchants prefer to maintain the recurring payments on their own instead of using Payment Consent. Providing this data indicates the request is an external recurring payment. Only effective when the <c>payment_method.type</c> is <c>card</c>, <c>applepay</c>, <c>googlepay</c>.</summary>
    [JsonProperty("external_recurring_data")]
    public PaymentIntentsCreateRequestExternalRecurringData? ExternalRecurringData { get; set; }

    /// <summary>When provided, it creates specified funds splits that are automatically released after the Payment Intent succeeds.</summary>
    [JsonProperty("funds_split_data")]
    public List<PaymentIntentsCreateRequestFundsSplitDataItem>? FundsSplitData { get; set; }

    /// <summary>Four-digit code to categorize the business or service. This field is only applicable for approved merchants to specify an alternative category code.</summary>
    [JsonProperty("merchant_category_code")]
    public string? MerchantCategoryCode { get; set; }

    /// <summary>The order unique identifier created in merchant's order system that corresponds to this Payment Intent. Maximum length is 64.</summary>
    [JsonProperty("merchant_order_id")]
    public string? MerchantOrderId { get; set; }

    /// <summary>URL of the merchant's website where the customer is completing the transaction.</summary>
    [JsonProperty("merchant_website_url")]
    public string? MerchantWebsiteUrl { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Payment Intent. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Purchase order related to this Payment Intent.</summary>
    [JsonProperty("order")]
    public PaymentIntentsCreateRequestOrder? Order { get; set; }

    /// <summary>The associated Payment Consent to set up along with the Payment Intent. Only effective when the <c>payment_method.type</c> is <c>card</c>.</summary>
    [JsonProperty("payment_consent")]
    public PaymentIntentsCreateRequestPaymentConsent? PaymentConsent { get; set; }

    /// <summary>The payment method details to confirm the Payment Intent. The Payment Intent will be confirmed automatically when <c>payment_method</c> is set.</summary>
    [JsonProperty("payment_method")]
    public PaymentIntentsCreateRequestPaymentMethod? PaymentMethod { get; set; }

    /// <summary>Options for Payment Method.</summary>
    [JsonProperty("payment_method_options")]
    public PaymentIntentsCreateRequestPaymentMethodOptions? PaymentMethodOptions { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The web page URL or application scheme URI to redirect the customer after payment authentication.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>Risk Control Options.</summary>
    [JsonProperty("risk_control_options")]
    public PaymentIntentsCreateRequestRiskControlOptions? RiskControlOptions { get; set; }
}
