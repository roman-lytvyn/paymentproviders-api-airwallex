using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciFeeDetail
{
    /// <summary>Fee amount.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Currency in which the fee is charged (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Fee type. One of: <c>ATM_ACCESS_FEE</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
