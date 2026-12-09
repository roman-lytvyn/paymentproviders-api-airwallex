using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Stablecoin wallet details for the payer.</summary>
public class DepositStablecoinWallet
{
    /// <summary>The blockchain address of the sender.</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>The stablecoin asset.</summary>
    [JsonProperty("asset")]
    public string? Asset { get; set; }

    /// <summary>The blockchain network.</summary>
    [JsonProperty("network")]
    public string? Network { get; set; }
}
