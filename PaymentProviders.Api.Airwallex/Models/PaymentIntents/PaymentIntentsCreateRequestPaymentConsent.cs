using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The associated Payment Consent to set up along with the Payment Intent. Only effective when the <c>payment_method.type</c> is <c>card</c>.</summary>
public class PaymentIntentsCreateRequestPaymentConsent
{
    /// <summary>Indicate whether the subsequent payments are scheduled. Only applicable when <c>next_triggered_by</c> is <c>merchant</c>. Default: <c>unscheduled</c>.</summary>
    /// <seealso cref="MerchantTriggerReason"/>
    [JsonProperty("merchant_trigger_reason")]
    public string? MerchantTriggerReason { get; set; }

    /// <summary>The party to trigger subsequent payments. One of <c>merchant</c>, <c>customer</c>.</summary>
    [JsonProperty("next_triggered_by")]
    public string? NextTriggeredBy { get; set; }

    /// <summary>Terms to specify how this Payment Consent will be used.</summary>
    [JsonProperty("terms_of_use")]
    public PaymentIntentsCreateRequestPaymentConsentTermsOfUse? TermsOfUse { get; set; }
}
