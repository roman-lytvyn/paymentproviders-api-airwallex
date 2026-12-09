using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationProduct
{
    /// <summary>The product currency. Please refer to supported currencies.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The product name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The product quantity.</summary>
    [JsonProperty("quantity")]
    public decimal? Quantity { get; set; }

    /// <summary>The product unit price.</summary>
    [JsonProperty("unit_price")]
    public decimal? UnitPrice { get; set; }
}
