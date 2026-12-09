using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Platform Liquidity Program.</summary>
public class PlatformLiquidityProgram
{
    /// <summary>Array of two-letter region codes, in ISO 3166-1 alpha-2 format, that determine which connected account regions may onboard to this program.</summary>
    [JsonProperty("supported_connected_account_regions")]
    public List<string>? SupportedConnectedAccountRegions { get; set; }

    /// <summary>The time the program was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier of the Platform Liquidity Program.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Array of program balance information.</summary>
    [JsonProperty("limit_balances")]
    public List<LimitBalance>? LimitBalances { get; set; }

    /// <summary>Name of the Platform Liquidity Program.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Status of the Platform Liquidity Program, either <c>ACTIVE</c> or <c>INACTIVE</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Array of currency configurations.</summary>
    [Obsolete("Deprecated by Airwallex.")]
    [JsonProperty("supported_currencies")]
    public List<SupportedCurrency>? SupportedCurrencies { get; set; }

    /// <summary>The time the program was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
