using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Per-currency limit balance for a program spending account.</summary>
public class ProgramSpendingAccountLimitBalance
{
    /// <summary>Amount available for new spending.</summary>
    [JsonProperty("available_amount")]
    public decimal? AvailableAmount { get; set; }

    /// <summary>Three-letter ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Amount reserved by pending spending.</summary>
    [JsonProperty("reserved_amount")]
    public decimal? ReservedAmount { get; set; }

    /// <summary>Sum of <c>available_amount</c> and <c>reserved_amount</c>.</summary>
    [JsonProperty("total_amount")]
    public decimal? TotalAmount { get; set; }
}
