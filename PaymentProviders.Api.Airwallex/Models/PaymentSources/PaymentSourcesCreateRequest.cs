using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentSourcesCreateRequest
{
    /// <summary>ID of the Billing Customer that this Payment Source belongs to.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>ID of the Payment Method associated with the Payment Source.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>ID of the linked payment account to collect payment. You can find this ID in the Airwallex web app &gt; Settings &gt; Account details, within the Account Information section. Required if you have more than 1 payment account in your organisation.</summary>
    [JsonProperty("linked_payment_account_id")]
    public string? LinkedPaymentAccountId { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Unique request ID specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
