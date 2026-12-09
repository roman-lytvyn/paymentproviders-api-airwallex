using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AmendmentCharge
{
    /// <summary>The amount of the financial adjustment (cancellation delta). Contact your account manager for settlement timing and configuration options.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The rate at which Airwallex executed the amendment (with Airwallex's liquidity provider partners).</summary>
    [JsonProperty("awx_rate")]
    public decimal? AwxRate { get; set; }

    /// <summary>The rate at which the client is being billed for the amendment (inherited from the client’s existing conversion rate configuration).</summary>
    [JsonProperty("client_rate")]
    public decimal? ClientRate { get; set; }

    /// <summary>The currency of the financial adjustment. This is always the non-fixed side of the original conversion.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The currency pair associated with <c>awx_rate</c> and <c>client_rate</c>.</summary>
    [JsonProperty("currency_pair")]
    public string? CurrencyPair { get; set; }

    /// <summary>Type of charge applied.</summary>
    /// <seealso cref="AmendmentChargeType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
