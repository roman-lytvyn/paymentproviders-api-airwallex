using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsConfirmRequest
{
    /// <summary>Agentic payment data for agent-initiated payments. Required when the payment method is an agentic token.</summary>
    [JsonProperty("agentic_payment_data")]
    public AgenticPaymentData? AgenticPaymentData { get; set; }

    /// <summary>Customer who intends to pay for the Payment Intent.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Client device information. It is recommended to provide this data to increase the odds of having frictionless 3DS.</summary>
    [JsonProperty("device_data")]
    public PaymentIntentsConfirmRequestDeviceData? DeviceData { get; set; }

    /// <summary>Some merchants prefer to maintain the recurring payments on their own instead of using Payment Consent. Providing this data indicates the request is an external recurring payment. Only effective when <c>payment_consent_id</c> is not present, and the <c>payment_method.type</c> must be one of <c>card</c>, <c>applepay</c>, <c>googlepay</c>.</summary>
    [JsonProperty("external_recurring_data")]
    public PaymentIntentsConfirmRequestExternalRecurringData? ExternalRecurringData { get; set; }

    /// <summary>When provided, it creates specified funds splits that are automatically released after the Payment Intent succeeds.</summary>
    [JsonProperty("funds_split_data")]
    public List<PaymentIntentsConfirmRequestFundsSplitDataItem>? FundsSplitData { get; set; }

    /// <summary>The associated Payment Consent to set up along with the Payment Intent.</summary>
    [JsonProperty("payment_consent")]
    public PaymentIntentsConfirmRequestPaymentConsent? PaymentConsent { get; set; }

    /// <summary>Unique identifier of the Payment Consent referenced for this recurring payment.</summary>
    [JsonProperty("payment_consent_id")]
    public string? PaymentConsentId { get; set; }

    /// <summary>The Payment Method to use for the Payment Intent.</summary>
    [JsonProperty("payment_method")]
    public PaymentIntentsConfirmRequestPaymentMethod? PaymentMethod { get; set; }

    /// <summary>Options for Payment Method.</summary>
    [JsonProperty("payment_method_options")]
    public PaymentIntentsConfirmRequestPaymentMethodOptions? PaymentMethodOptions { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The web page URL or application scheme URI to redirect the customer after payment authentication or cancellation.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>Indicates who initiated the payment — the <c>merchant</c> or the <c>customer</c>. - <c>merchant</c>: The payment is initiated by the merchant to collect a subsequent payment where the customer is not in session. - <c>customer</c>: The payment is initiated by the customer using stored payment method details.</summary>
    [JsonProperty("triggered_by")]
    public string? TriggeredBy { get; set; }
}
