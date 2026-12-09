using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Request to adjust a program spending account's limit policy and per-currency limits.</summary>
public class PlatformLiquidityProgramsSpendingAccountsAdjustLimitsRequest
{
    /// <summary>Non-empty signed per-currency adjustments for <c>ENFORCED</c>; omitted for <c>BYPASSED</c>.</summary>
    [JsonProperty("limit_adjustments")]
    public List<PlatformLiquidityProgramsSpendingAccountsAdjustLimitsRequestLimitAdjustmentsItem>? LimitAdjustments { get; set; }

    /// <summary>Target limit policy.</summary>
    /// <seealso cref="PlatformLiquidityProgramsSpendingAccountsAdjustLimitsRequestLimitPolicy"/>
    [JsonProperty("limit_policy")]
    public string? LimitPolicy { get; set; }

    /// <summary>A globally unique UUID specified by the client to ensure idempotency. If the request times out, retry with the same <c>request_id</c>.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
