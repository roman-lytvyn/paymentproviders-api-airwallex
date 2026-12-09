using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciRemainingLimits
{
    /// <summary>Remaining Cash Withdrawal Limits for Intervals.</summary>
    [JsonProperty("cash_withdrawal_limits")]
    public List<NonPciRemainingLimit>? CashWithdrawalLimits { get; set; }

    /// <summary>Currency of transaction limits (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Remaining limits for Intervals.</summary>
    [JsonProperty("limits")]
    public List<NonPciRemainingLimit>? Limits { get; set; }
}
