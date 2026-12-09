using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class UsageEvent
{
    /// <summary>ID of the Billing Customer related to this usage event.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>The name of the event. Corresponds with the <c>event_name</c> field on a meter.</summary>
    [JsonProperty("event_name")]
    public string? EventName { get; set; }

    /// <summary>Time when this event happened.</summary>
    [JsonProperty("happened_at")]
    public string? HappenedAt { get; set; }

    /// <summary>Time when this usage event was ingested.</summary>
    [JsonProperty("ingested_at")]
    public string? IngestedAt { get; set; }

    /// <summary>Unique identifier of this event in the merchant's system. Maximum length is 64.</summary>
    [JsonProperty("merchant_event_id")]
    public string? MerchantEventId { get; set; }

    /// <summary>The payload of events, which contains arbitrary key-value pairs storing properties of the event.</summary>
    [JsonProperty("properties")]
    public Dictionary<string, Dictionary<string, dynamic>>? Properties { get; set; }

    /// <summary>Indicates the status of the event. If <c>true</c>, it means the event has been voided and would not be counted into meter result calculation.</summary>
    [JsonProperty("voided")]
    public bool? Voided { get; set; }

    /// <summary>Time when this usage event was voided.</summary>
    [JsonProperty("voided_at")]
    public string? VoidedAt { get; set; }
}
