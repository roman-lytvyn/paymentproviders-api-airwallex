using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Withdrawal request for platform liquidity program.</summary>
public class PlatformLiquidityProgramsWithdrawRequest
{
    /// <summary>Withdraw amount, greater than 0.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Currency in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>A unique request identifier specified by the client. It's used by Airwallex for idempotency check. In case of timeout, the client can retry with the same <c>request_id</c>.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
