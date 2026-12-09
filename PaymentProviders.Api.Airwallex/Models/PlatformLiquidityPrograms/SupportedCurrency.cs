using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Currency configuration.</summary>
public class SupportedCurrency
{
    /// <summary>Three-letter ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Low balance threshold amount. When the available balance drops below this threshold, the low balance webhook will be triggered.</summary>
    [JsonProperty("low_balance_threshold")]
    public decimal? LowBalanceThreshold { get; set; }
}
