using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Some merchants prefer to maintain the recurring payments on their own instead of using Payment Consent. Providing this data indicates the request is an external recurring payment. Only effective when the <c>payment_method.type</c> is <c>card</c>, <c>applepay</c>, <c>googlepay</c>.</summary>
public class PaymentIntentsCreateRequestExternalRecurringData
{
    /// <summary>Set this to <c>true</c> if it is the initial transaction request in a recurring series. Default: <c>false</c>.</summary>
    [JsonProperty("initial_payment")]
    public bool? InitialPayment { get; set; }

    /// <summary>The Mastercard Transaction Link Identifier (TLID), assigned when the original payment in a recurring series is authorized, carried as ISO 8583 DE 105 Subfield 1. Provide it on subsequent merchant-initiated payments so issuers can link the series to the original authorization. - Pass it only on subsequent recurring payments over <c>card</c> where <c>triggered_by</c> is <c>merchant</c> and <c>initial_payment</c> is <c>false</c>.</summary>
    [JsonProperty("lifecycle_id")]
    public string? LifecycleId { get; set; }

    /// <summary>Indicate if this subsequent payment is scheduled. Only applicable when <c>triggered_by</c> is <c>merchant</c>. One of <c>scheduled</c>, <c>unscheduled</c>, <c>installments</c>. Default: <c>scheduled</c>.</summary>
    [JsonProperty("merchant_trigger_reason")]
    public string? MerchantTriggerReason { get; set; }

    /// <summary>The original transaction reference which can be provided to increase the odds of getting approved by issuer when <c>triggered_by</c> is <c>merchant</c> (not in customer's presence). Do not pass this value when <c>initial_payment</c> is <c>true</c> or if you are not clear about the valid formats (as listed below). - Visa (<c>card</c>) - 15 digits unique ID Visa assigns to the response of the original authorization request, i.e. <c>123456789012345</c> - Mastercard (<c>card</c>) - 13 characters trace id (DE 63 Subfield 1 &amp; 2 + DE 15) from the response of the original authorization request, i.e. <c>MCC123ABC0101</c>.</summary>
    [JsonProperty("original_transaction_id")]
    public string? OriginalTransactionId { get; set; }

    /// <summary>Terms to specify how this Payment Consent will be used.</summary>
    [JsonProperty("terms_of_use")]
    public PaymentIntentsCreateRequestExternalRecurringDataTermsOfUse? TermsOfUse { get; set; }

    /// <summary>The party who initiated this subsequent payment request. One of <c>merchant</c>, <c>customer</c>.</summary>
    [JsonProperty("triggered_by")]
    public string? TriggeredBy { get; set; }
}
