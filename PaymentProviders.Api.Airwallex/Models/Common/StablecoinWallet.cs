using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Beneficiary's stablecoin wallet details where the payment will be credited.</summary>
public class StablecoinWallet
{
    /// <summary>Blockchain wallet address of the beneficiary.</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>Stablecoin asset type, e.g., <c>USDC</c>.</summary>
    [JsonProperty("asset")]
    public string? Asset { get; set; }

    /// <summary>Blockchain network, e.g., <c>ETHEREUM</c>.</summary>
    [JsonProperty("network")]
    public string? Network { get; set; }
}
