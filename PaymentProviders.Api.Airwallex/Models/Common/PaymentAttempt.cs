using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Latest Payment Attempt that was created under the Payment Intent.</summary>
public class PaymentAttempt
{
    /// <summary>Acquirer reference number of the card payment. Will be populated after the payment attempt has transitioned to the <c>CAPTURE_REQUESTED</c> or <c>SETTLED</c> status.</summary>
    [JsonProperty("acquirer_reference_number")]
    public string? AcquirerReferenceNumber { get; set; }

    /// <summary>Fulfillment outcome recorded on the Payment Attempt for agent-initiated payments. Contains the finalized fulfillment selections confirmed during the agentic payment flow.</summary>
    [JsonProperty("agentic_payment_data")]
    public AgenticPaymentDataResponse? AgenticPaymentData { get; set; }

    /// <summary>Amount of the Payment Attempt.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Authentication data which contains AVS result, CVC result, three domain secure result and fraud evaluation result.</summary>
    [JsonProperty("authentication_data")]
    public AuthenticationData? AuthenticationData { get; set; }

    /// <summary>Authorization response code from issuer when the payment is authorized successfully.</summary>
    [JsonProperty("authorization_code")]
    public string? AuthorizationCode { get; set; }

    /// <summary>Captured amount.</summary>
    [JsonProperty("captured_amount")]
    public decimal? CapturedAmount { get; set; }

    /// <summary>Time at which this Payment Attempt was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency of the Payment Attempt.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Present when DCC amount is available and DCC currency is different from Payment Intent currency. DCC could be conducted either by third party or Airwallex when using Airwallex DCC product.</summary>
    [JsonProperty("dcc_data")]
    public Dcc? DccData { get; set; }

    /// <summary>Payment Attempt failure code. One of <c>authentication_failed</c>, <c>capture_failed</c>, <c>authorization_failed</c>, <c>provider_unavailable</c>, <c>system_unavailable</c>, <c>fraud_rejected</c>.</summary>
    [JsonProperty("failure_code")]
    public string? FailureCode { get; set; }

    /// <summary>Failure details. Only applicable when status is FAILED.</summary>
    [JsonProperty("failure_details")]
    public PaymentAcceptanceFailureDetails? FailureDetails { get; set; }

    /// <summary>Unique identifier for the Payment Attempt.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>An advice code from issuer to provide more details about the payment. It can be useful when implementing a retry logic for declined payments.</summary>
    [JsonProperty("merchant_advice_code")]
    public string? MerchantAdviceCode { get; set; }

    /// <summary>Merchant order unique identifier of the Payment Attempt.</summary>
    [JsonProperty("merchant_order_id")]
    public string? MerchantOrderId { get; set; }

    /// <summary>Payment Consent unique identifier of the Payment Attempt.</summary>
    [JsonProperty("payment_consent_id")]
    public string? PaymentConsentId { get; set; }

    /// <summary>Payment Intent unique identifier of the Payment Attempt.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }

    /// <summary>Payment Method used by the Payment Attempt.</summary>
    [JsonProperty("payment_method")]
    public AttemptPaymentMethodDetail? PaymentMethod { get; set; }

    /// <summary>Options for Payment Method.</summary>
    [JsonProperty("payment_method_options")]
    public PaymentMethodOption? PaymentMethodOptions { get; set; }

    /// <summary>The unique transaction identifier for a Payment Attempt, assigned by the payment provider (card issuers or local payment method providers such as Google Pay, i DEAL, etc.).</summary>
    [JsonProperty("payment_method_transaction_id")]
    public string? PaymentMethodTransactionId { get; set; }

    /// <summary>The original response code from the payment method provider (or issuer for card).</summary>
    [JsonProperty("provider_original_response_code")]
    public string? ProviderOriginalResponseCode { get; set; }

    /// <summary>Human-readable description of <c>provider_original_response_code</c>, describing the reason returned by the issuer.</summary>
    [JsonProperty("provider_original_response_description")]
    public string? ProviderOriginalResponseDescription { get; set; }

    /// <summary>Deprecated. Use <c>payment_method_transaction_id</c> instead.</summary>
    [Obsolete("Deprecated by Airwallex.")]
    [JsonProperty("provider_transaction_id")]
    public string? ProviderTransactionId { get; set; }

    /// <summary>Refunded amount.</summary>
    [JsonProperty("refunded_amount")]
    public decimal? RefundedAmount { get; set; }

    /// <summary>Through which channel the merchant will get this payment settled. Possible values are <c>airwallex</c>, <c>paypal</c>, <c>amex</c>. If <c>airwallex</c> is returned, this payment will be settled to merchant's Airwallex wallet, otherwise it will be settled externally.</summary>
    [JsonProperty("settle_via")]
    public string? SettleVia { get; set; }

    /// <summary>- RECEIVED: The Payment Attempt has been created upon request. - AUTHENTICATION_REDIRECTED: The Payment Attempt is waiting for further customer action of authentication, e.g. 3DS verification and QR code scan. - PENDING_AUTHORIZATION: The Payment Attempt authorization request has been accepted and is pending the final result from the provider. - AUTHORIZED: The Payment Attempt was successfully authorized. It will either be automatically captured or require a manual capture to finalize the payment. Please be aware that capturing the payment is not possible if the Payment Intent status is PENDING_REVIEW. - CAPTURE_REQUESTED: The Payment Attempt has been successfully requested for capture. The payment is complete. - EXPIRED: The Payment Attempt expired after the allowed payment time. Please create a new Payment Attempt to retry. - CANCELLED: The Payment Attempt has been cancelled. The previously authorized amount (if any) will be returned to the customer. - FAILED: The Payment Attempt has failed. Please create a new Payment Attempt to retry. - SETTLED: Airwallex has received the settlement from the provider. We will settle the funds in your wallet. - PAID: Airwallex has settled the funds in your wallet.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Airwallex terminal unique identifier used to process the payment attempt.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }

    /// <summary>Last time at which this Payment Attempt was updated or operated on.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
