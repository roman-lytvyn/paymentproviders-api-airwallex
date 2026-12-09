using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PriceTier
{
    /// <summary>The flat amount to be charged for this tier when pricing model is <c>GRADUATED</c>, or the overall flat amount to be charged when pricing model is <c>VOLUME</c>.</summary>
    [JsonProperty("flat_amount")]
    public decimal? FlatAmount { get; set; }

    /// <summary>The sequential position of the tier within the price definition. Starts from 1.</summary>
    [JsonProperty("level")]
    public long? Level { get; set; }

    /// <summary>Defines how quantity is grouped into billable lots. The unit_amount is then applied per lot. If not set, quantity is treated as the number of billable lots. Only applicable for <c>VOLUME</c> and <c>GRADUATED</c> prices.</summary>
    [JsonProperty("lot")]
    public PriceLot? Lot { get; set; }

    /// <summary>The per-unit amount to be charged for this tier when pricing model is <c>GRADUATED</c>, or the overall per-unit amount to be charged when pricing model is <c>VOLUME</c>.</summary>
    [JsonProperty("unit_amount")]
    public decimal? UnitAmount { get; set; }

    /// <summary>Description of the billable unit for the tier.</summary>
    [JsonProperty("unit_description")]
    public string? UnitDescription { get; set; }

    /// <summary>The upper quantity limit of this tier. This tier is applicable when the quantity does not exceed the upper bound of this tier, and is greater than the upper bound of the tier below it(or <c>0</c> if this is the first tier). For the last tier, the upper bound must be left empty.</summary>
    [JsonProperty("upper_bound")]
    public decimal? UpperBound { get; set; }
}
