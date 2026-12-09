using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Signed adjustment to one currency's available limit.</summary>
public class PlatformLiquidityProgramsSpendingAccountsAdjustLimitsRequestLimitAdjustmentsItem
{
    /// <summary>Amount to adjust the available limit. Positive values increase the limit; negative values decrease it. Supports up to two decimal places.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Supported uppercase three-letter ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
