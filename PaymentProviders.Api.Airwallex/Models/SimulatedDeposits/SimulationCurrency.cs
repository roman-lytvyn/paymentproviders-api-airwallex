using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Fee currency of the transaction (3-letter ISO-4217 code).</summary>
public class SimulationCurrency
{
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }

    [JsonProperty("precision")]
    public long? Precision { get; set; }

    [JsonProperty("value")]
    public string? Value { get; set; }
}
