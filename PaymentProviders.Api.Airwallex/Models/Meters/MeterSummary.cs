using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class MeterSummary
{
    /// <summary>ID of the Billing Customer object.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>The event property keys and values this summary is broken down by. Only present when <c>grouped_by_dimensions</c> is specified in the request.</summary>
    [JsonProperty("dimension_values")]
    public Dictionary<string, string>? DimensionValues { get; set; }

    /// <summary>The number of usage events that contributed to the value.</summary>
    [JsonProperty("event_count")]
    public long? EventCount { get; set; }

    /// <summary>Start time of the summary period (inclusive).</summary>
    [JsonProperty("from_happened_at")]
    public string? FromHappenedAt { get; set; }

    /// <summary>ID of the Meter object.</summary>
    [JsonProperty("meter_id")]
    public string? MeterId { get; set; }

    /// <summary>End time of the summary period (exclusive).</summary>
    [JsonProperty("to_happened_at")]
    public string? ToHappenedAt { get; set; }

    /// <summary>The aggregated value based on the meter's aggregation type.</summary>
    [JsonProperty("value")]
    public decimal? Value { get; set; }
}
