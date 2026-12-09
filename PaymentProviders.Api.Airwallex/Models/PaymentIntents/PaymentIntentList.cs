using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentList
{
    /// <summary>Additional info for the transaction.</summary>
    [JsonProperty("additional_info")]
    public PaymentAcceptanceAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Payment amount. This is the order amount you would like to charge your customer.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Reason for cancelling the Payment Intent. Only present when the Payment Intent was successfully cancelled, i.e. status is <c>CANCELLED</c>.</summary>
    [JsonProperty("cancellation_reason")]
    public string? CancellationReason { get; set; }

    /// <summary>Last time at which this Payment Intent was cancelled. Only present when the Payment Intent was successfully cancelled, i.e. status is <c>CANCELLED</c>.</summary>
    [JsonProperty("cancelled_at")]
    public string? CancelledAt { get; set; }

    /// <summary>Amount that captured from this Payment Intent.</summary>
    [JsonProperty("captured_amount")]
    public decimal? CapturedAmount { get; set; }

    /// <summary>Payment Intent's client secret for browser or app. Returned by Payment Intent create API or Payment Intent retrieve API The provided client_secret is valid for 60 minutes.</summary>
    [JsonProperty("client_secret")]
    public string? ClientSecret { get; set; }

    /// <summary>Account identifier of the connected account.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>The unique identifier of the conversion quote applied to the intent.</summary>
    [JsonProperty("conversion_quote_id")]
    public string? ConversionQuoteId { get; set; }

    /// <summary>Time at which this Payment Intent was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Amount currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The details of the customer who is making a business payment for this Payment Intent, in which case it's not desired to create a Customer API resource.</summary>
    [JsonProperty("customer")]
    public CustomerDetails? Customer { get; set; }

    /// <summary>The unique identifier of the Customer who is paying for this Payment Intent.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Descriptor that will be displayed to the customer.</summary>
    [JsonProperty("descriptor")]
    public string? Descriptor { get; set; }

    /// <summary>The data that will create funds splits automatically after the Payment Intent succeeds.</summary>
    [JsonProperty("funds_split_data")]
    public List<FundsSplitData>? FundsSplitData { get; set; }

    /// <summary>Unique identifier for the Payment Intent.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Invoice unique identifier.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>Latest Payment Attempt that was created under the Payment Intent.</summary>
    [JsonProperty("latest_payment_attempt")]
    public PaymentAttemptId? LatestPaymentAttempt { get; set; }

    /// <summary>Four-digit code to categorize the business or service. This field is only applicable for approved merchants to specify an alternative category code.</summary>
    [JsonProperty("merchant_category_code")]
    public string? MerchantCategoryCode { get; set; }

    /// <summary>The order unique identifier created in merchant's order system that corresponds to this Payment Intent.</summary>
    [JsonProperty("merchant_order_id")]
    public string? MerchantOrderId { get; set; }

    /// <summary>URL of the merchant's website where the customer is completing the transaction.</summary>
    [JsonProperty("merchant_website_url")]
    public string? MerchantWebsiteUrl { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this Payment Intent. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Next action for merchant.</summary>
    [JsonProperty("next_action")]
    public PaymentAcceptanceNextAction? NextAction { get; set; }

    /// <summary>Purchase order related to this Payment Intent.</summary>
    [JsonProperty("order")]
    public PaymentAcceptancePurchaseOrder? Order { get; set; }

    /// <summary>The associated Payment Consent to set up along with the Payment Intent.</summary>
    [JsonProperty("payment_consent")]
    public PaymentConsentOptions? PaymentConsent { get; set; }

    /// <summary>Unique identifier of the Payment Consent related to this Payment Intent.</summary>
    [JsonProperty("payment_consent_id")]
    public string? PaymentConsentId { get; set; }

    /// <summary>Payment Link unique identifier (if this intent was created by Payment Link).</summary>
    [JsonProperty("payment_link_id")]
    public string? PaymentLinkId { get; set; }

    /// <summary>Options for Payment Method.</summary>
    [JsonProperty("payment_method_options")]
    public PaymentMethodOptionsForCreate? PaymentMethodOptions { get; set; }

    /// <summary>Unique request identifier specified by the merchant in the last operation.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The web page URL or application scheme URI to redirect the customer after payment authentication.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>Risk Control Options.</summary>
    [JsonProperty("risk_control_options")]
    public RiskControlOptions? RiskControlOptions { get; set; }

    /// <summary>Please note that this list of statuses is not exhaustive, you should be prepared to handle intent statuses beyond those explicitly mentioned. - REQUIRES_PAYMENT_METHOD: The Payment Intent is waiting for the confirm request. - This status is returned right after the Payment Intent is created or the previous Payment Attempt has failed or expired. - REQUIRES_CUSTOMER_ACTION: The Payment Intent is waiting for further customer action of authentication, e.g. 3DS verification and QR code scan. Please check the <c>next_action</c>. - PENDING_REVIEW: The Payment Intent was successfully authorized, but it is currently under review for risk compliance. - REQUIRES_CAPTURE: The Payment Intent is waiting for your capture to complete the payment. - PENDING: The Payment Intent is pending the final result from the provider. No further action is required. - SUCCEEDED: The Payment Intent has succeeded. The payment is complete. - CANCELLED: The Payment Intent has been canceled by your request. The payment is closed.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Indicates who initiated the payment — the <c>merchant</c> or the <c>customer</c>. - <c>merchant</c>: The payment is initiated by the merchant to collect a subsequent payment where the customer is not in session. - <c>customer</c>: The payment is initiated by the customer using stored payment method details.</summary>
    [JsonProperty("triggered_by")]
    public string? TriggeredBy { get; set; }

    /// <summary>Last time at which this Payment Intent was updated or operated on.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
