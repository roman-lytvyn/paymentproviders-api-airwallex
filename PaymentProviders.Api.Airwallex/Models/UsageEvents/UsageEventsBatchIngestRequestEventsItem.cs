using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class UsageEventsBatchIngestRequestEventsItem
{
    /// <summary>ID of the Billing Customer related to this usage event.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>The name of the event. Corresponds with the <c>event_name</c> field on a meter.</summary>
    [JsonProperty("event_name")]
    public string? EventName { get; set; }

    /// <summary>Time when this event happened. Must be within the past 35 days or up to 5 minutes in the future. Defaults to now.</summary>
    [JsonProperty("happened_at")]
    public string? HappenedAt { get; set; }

    /// <summary>A unique identifier for the event. This value must be unique within a rolling 35-day period and is limited to a maximum of 64 characters.</summary>
    [JsonProperty("merchant_event_id")]
    public string? MerchantEventId { get; set; }

    /// <summary>The payload of events, which contains arbitrary key-value pairs storing properties of the event.</summary>
    [JsonProperty("properties")]
    public Dictionary<string, string>? Properties { get; set; }
}
