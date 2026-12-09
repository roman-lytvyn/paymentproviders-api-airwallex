using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>A Rate Card Item represents the price for one dimension combination within a Rate Card version.</summary>
public class RateCardItem
{
    /// <summary>Time when this rate card item was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The dimension values this item applies to. Each key must be one of the Rate Card Version's <c>dimension_keys</c> (a subset is allowed). Any key omitted here acts as a wildcard, matching any value for that dimension; an empty object matches all usage (a catch-all).</summary>
    [JsonProperty("dimension_values")]
    public Dictionary<string, string>? DimensionValues { get; set; }

    /// <summary>ID of the Rate Card Item object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Defines how quantity is grouped into billable lots. The <c>unit_amount</c> is then applied per lot. If not set, quantity is treated as the number of billable lots. Only applicable for <c>PER_UNIT</c>.</summary>
    [JsonProperty("lot")]
    public RateCardItemLot? Lot { get; set; }

    /// <summary>Specify how to calculate the total billing amount when a quantity is provided. One of - <c>PER_UNIT</c>: a fixed price per unit quantity. - <c>VOLUME</c>: the unit price is based on which tier the total quantity falls in. - <c>GRADUATED</c>: the unit price changes as the quantity increases.</summary>
    [JsonProperty("pricing_model")]
    public string? PricingModel { get; set; }

    /// <summary>ID of the Rate Card this item belongs to.</summary>
    [JsonProperty("rate_card_id")]
    public string? RateCardId { get; set; }

    /// <summary>List of quantity-based pricing tiers for this item. Only present when the pricing model is <c>VOLUME</c> or <c>GRADUATED</c>.</summary>
    [JsonProperty("tiers")]
    public List<RateCardItemTier>? Tiers { get; set; }

    /// <summary>The amount to be charged per product unit. Only present when the pricing model is <c>PER_UNIT</c>.</summary>
    [JsonProperty("unit_amount")]
    public decimal? UnitAmount { get; set; }

    /// <summary>Description of the billable unit for this item.</summary>
    [JsonProperty("unit_description")]
    public string? UnitDescription { get; set; }
}
