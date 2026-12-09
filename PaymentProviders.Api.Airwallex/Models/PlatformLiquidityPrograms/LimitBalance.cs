using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Limit balance information.</summary>
public class LimitBalance
{
    /// <summary>Available balance.</summary>
    [JsonProperty("available_amount")]
    public decimal? AvailableAmount { get; set; }

    /// <summary>Three-letter ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Reserved balance.</summary>
    [JsonProperty("reserved_amount")]
    public decimal? ReservedAmount { get; set; }

    /// <summary>Account total balance.</summary>
    [JsonProperty("total_amount")]
    public decimal? TotalAmount { get; set; }
}
