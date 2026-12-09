using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class RateDetail
{
    /// <summary>The total amount being bought at the respective level.</summary>
    [JsonProperty("buy_amount")]
    public decimal? BuyAmount { get; set; }

    /// <seealso cref="RateDetailLevel"/>
    [JsonProperty("level")]
    public string? Level { get; set; }

    /// <summary>The exchange rate from the respective level's perspective.</summary>
    [JsonProperty("rate")]
    public decimal? Rate { get; set; }

    /// <summary>The total amount being sold at the respective level.</summary>
    [JsonProperty("sell_amount")]
    public decimal? SellAmount { get; set; }
}
