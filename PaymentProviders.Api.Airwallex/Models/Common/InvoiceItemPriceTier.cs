using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The price tier this line item belongs to. Only present for graduated or volume pricing.</summary>
public class InvoiceItemPriceTier
{
    /// <summary>The flat amount to be charged for this tier when pricing model is <c>GRADUATED</c>, or the overall flat amount to be charged when pricing model is <c>VOLUME</c>.</summary>
    [JsonProperty("flat_amount")]
    public decimal? FlatAmount { get; set; }

    /// <summary>The sequential position of the tier within the price definition. Starts from 1.</summary>
    [JsonProperty("level")]
    public long? Level { get; set; }

    /// <summary>The lower quantity limit of this tier (inclusive). For the first tier, the lower bound is 0.</summary>
    [JsonProperty("lower_bound")]
    public decimal? LowerBound { get; set; }

    /// <summary>The per-unit amount to be charged for this tier when pricing model is <c>GRADUATED</c>, or the overall per-unit amount to be charged when pricing model is <c>VOLUME</c>.</summary>
    [JsonProperty("unit_amount")]
    public decimal? UnitAmount { get; set; }

    /// <summary>The upper quantity limit of this tier (exclusive). For the last tier, the upper bound is null.</summary>
    [JsonProperty("upper_bound")]
    public decimal? UpperBound { get; set; }
}
