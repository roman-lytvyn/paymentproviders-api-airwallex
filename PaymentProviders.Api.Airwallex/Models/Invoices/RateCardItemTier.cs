using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>A quantity-based pricing tier for a Rate Card Item.</summary>
public class RateCardItemTier
{
    /// <summary>The flat amount to be charged for this tier when pricing model is <c>GRADUATED</c>, or the overall flat amount to be charged when pricing model is <c>VOLUME</c>.</summary>
    [JsonProperty("flat_amount")]
    public decimal? FlatAmount { get; set; }

    /// <summary>The sequential position of the tier within the item definition. Starts from 1.</summary>
    [JsonProperty("level")]
    public long? Level { get; set; }

    /// <summary>Defines how quantity is grouped into billable lots. The <c>unit_amount</c> is then applied per lot. Only applicable for <c>VOLUME</c> and <c>GRADUATED</c>.</summary>
    [JsonProperty("lot")]
    public RateCardItemLot? Lot { get; set; }

    /// <summary>The per-unit amount to be charged for this tier when pricing model is <c>GRADUATED</c>, or the overall per-unit amount to be charged when pricing model is <c>VOLUME</c>.</summary>
    [JsonProperty("unit_amount")]
    public decimal? UnitAmount { get; set; }

    /// <summary>Description of the billable unit for the tier.</summary>
    [JsonProperty("unit_description")]
    public string? UnitDescription { get; set; }

    /// <summary>The upper quantity limit of this tier. For the last tier, the upper bound must be left empty.</summary>
    [JsonProperty("upper_bound")]
    public decimal? UpperBound { get; set; }
}
