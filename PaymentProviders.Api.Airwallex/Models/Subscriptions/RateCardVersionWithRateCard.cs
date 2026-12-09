using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The pinned Rate Card Version on a Subscription Item, including the associated Rate Card.</summary>
public class RateCardVersionWithRateCard
{
    /// <summary>Time when this rate card version was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Subset of or equal to the Meter's <c>dimension_keys</c>. Defines which dimension keys are used in each item's <c>dimension_values</c>. Append-only across versions — a new version's set must contain all keys from the previous version.</summary>
    [JsonProperty("dimension_keys")]
    public List<string>? DimensionKeys { get; set; }

    /// <summary>The Rate Card this version belongs to.</summary>
    [JsonProperty("rate_card")]
    public RateCard? RateCard { get; set; }

    /// <summary>ID of the Rate Card this version belongs to.</summary>
    [JsonProperty("rate_card_id")]
    public string? RateCardId { get; set; }

    /// <summary>The version number within the Rate Card, starting from <c>1</c>.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
