using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Conversion details of a transfer with currency conversions.</summary>
public class SimulationUnderlyingConversion
{
    /// <summary>The currency pair of the conversion.</summary>
    [JsonProperty("currency_pair")]
    public string? CurrencyPair { get; set; }

    /// <summary>The rate of the conversion.</summary>
    [JsonProperty("rate")]
    public decimal? Rate { get; set; }
}
