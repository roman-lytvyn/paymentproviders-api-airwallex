using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentConsent
{
    /// <summary>Payment Consent's client secret for browser or app. Only returned by Payment Consent create API. The provided client_secret is valid for 60 minutes.</summary>
    [JsonProperty("client_secret")]
    public string? ClientSecret { get; set; }

    /// <summary>Account identifier of the connected account.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>Time at which this Payment Consent was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier from Airwallex of the customer who will make the payment with this Payment Consent.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Disable reason. Only applicable when status is <c>DISABLED</c>.</summary>
    [JsonProperty("disable_reason")]
    public string? DisableReason { get; set; }

    /// <summary>Verification failure reason. Only applicable when status is <c>REQUIRES_PAYMENT_METHOD</c> and <c>REQUIRES_CUSTOMER_ACTION</c>.</summary>
    [JsonProperty("failure_reason")]
    public FailureReason? FailureReason { get; set; }

    /// <summary>Unique identifier of this Payment Consent.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique identifier of the initial Payment Intent confirmed with this Payment Consent.</summary>
    [JsonProperty("initial_payment_intent_id")]
    public string? InitialPaymentIntentId { get; set; }

    /// <summary>An authorization from shopper to merchant to debit payments from their bank account.</summary>
    [JsonProperty("mandate")]
    public PaymentAcceptanceMandate? Mandate { get; set; }

    /// <summary>Only applicable when <c>next_triggered_by</c> is <c>merchant</c>. One of <c>scheduled</c>, <c>unscheduled</c>, <c>installments</c>.</summary>
    [JsonProperty("merchant_trigger_reason")]
    public string? MerchantTriggerReason { get; set; }

    /// <summary>A set of key-value pairs that can be attached to this Payment Consent. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Next action for merchant.</summary>
    [JsonProperty("next_action")]
    public PaymentConsentNextAction? NextAction { get; set; }

    /// <summary>The party to trigger subsequent payments. One of <c>merchant</c>, <c>customer</c>.</summary>
    [JsonProperty("next_triggered_by")]
    public string? NextTriggeredBy { get; set; }

    /// <summary>Payment Method information attached for subsequent payments.</summary>
    [JsonProperty("payment_method")]
    public PaymentMethodDetailsForConsent? PaymentMethod { get; set; }

    /// <summary>Unique request identifier specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>- REQUIRES_PAYMENT_METHOD: Populate <c>payment_method</c> when calling verify. - This value is returned if <c>payment_method</c> is either null, or the <c>payment_method</c> has failed during verify, and a different <c>payment_method</c> should be provided. - REQUIRES_CUSTOMER_ACTION: Pending customer action, see <c>next_action</c> for details. - PENDING: The mandate of the Payment Consent has been submitted. It only occurs when payment method type is <c>bacs_direct_debit</c>. You need to wait for the final result. The status will become <c>DISABLED</c> if the mandate is rejected or <c>VERIFIED</c> if the mandate is accepted. - PAUSED: The active mandate of the Payment Consent has been paused. The Payment Consent can be paused only when the previous status was <c>VERIFIED</c>. It only occurs when payment method type is <c>payto</c>. The status will become <c>DISABLED</c> if the mandate is canceled or <c>VERIFIED</c> if the mandate is resumed. - VERIFIED: The Payment Consent has been verified and it can be used for subsequent payments. - DISABLED: The Payment Consent is disabled. You cannot verify it again.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The terms of this consent.</summary>
    [JsonProperty("terms_of_use")]
    public TermsOfUse? TermsOfUse { get; set; }

    /// <summary>Time at which this Payment Consent was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
