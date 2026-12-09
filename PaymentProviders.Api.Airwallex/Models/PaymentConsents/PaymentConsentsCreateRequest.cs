using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentConsentsCreateRequest
{
    /// <summary>Airwallex assigned account identifier of the connected entity(another account which is linked with platform). It is to be used by the platform to indicate the connected entity in the transaction where platform is the owner of transaction. Notice: This can not be used with x-on-behalf-of header together.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>Unique identifier from Airwallex of the customer who will make the payment with this Payment Consent.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Indicate whether the subsequent payments are scheduled. Only applicable when <c>next_triggered_by</c> is <c>merchant</c>. Default: <c>unscheduled</c>.</summary>
    /// <seealso cref="MerchantTriggerReason"/>
    [JsonProperty("merchant_trigger_reason")]
    public string? MerchantTriggerReason { get; set; }

    /// <summary>A set of key-value pairs that can be attached to this Payment Consent. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>The party to trigger subsequent payments.</summary>
    /// <seealso cref="PaymentConsentsCreateRequestNextTriggeredBy"/>
    [JsonProperty("next_triggered_by")]
    public string? NextTriggeredBy { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Terms to specify how this Payment Consent will be used.</summary>
    [JsonProperty("terms_of_use")]
    public PaymentConsentsCreateRequestTermsOfUse? TermsOfUse { get; set; }
}
