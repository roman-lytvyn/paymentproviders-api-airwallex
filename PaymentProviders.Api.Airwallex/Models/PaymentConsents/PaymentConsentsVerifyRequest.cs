using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentConsentsVerifyRequest
{
    /// <summary>Descriptor that may be displayed to the customer during the verification.</summary>
    [JsonProperty("descriptor")]
    public string? Descriptor { get; set; }

    /// <summary>Client device information. It is recommended to provide this data to increase the odds of having frictionless 3DS.</summary>
    [JsonProperty("device_data")]
    public PaymentConsentsVerifyRequestDeviceData? DeviceData { get; set; }

    /// <summary>Payment Method information that will be used for subsequent payments. When <c>payment_method.type</c> is set to <c>card</c>, <c>ach_direct_debit</c>, <c>bacs_direct_debit</c>, <c>becs_direct_debit</c>, <c>sepa_direct_debit</c>, <c>eft_direct_debit</c>, <c>googlepay</c>, <c>applepay</c>, caller must provide either the <c>payment_method.id</c> of an existing Payment Method or the full payload of payment method information with which we will generate a new Payment Method.</summary>
    [JsonProperty("payment_method")]
    public PaymentConsentsVerifyRequestPaymentMethod? PaymentMethod { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The web page URL or application scheme URI to redirect the customer after Payment Consent verification.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>Risk Control Options.</summary>
    [JsonProperty("risk_control_options")]
    public PaymentConsentsVerifyRequestRiskControlOptions? RiskControlOptions { get; set; }

    /// <summary>Additional information needed to verify a Payment Consent.</summary>
    [JsonProperty("verification_options")]
    public PaymentConsentsVerifyRequestVerificationOptions? VerificationOptions { get; set; }
}
