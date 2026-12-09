using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BeneficiariesValidateRequestBeneficiaryStablecoinWallet
{
    /// <summary>Stablecoin asset type, e.g., <c>USDC</c>.</summary>
    [JsonProperty("asset")]
    public string? Asset { get; set; }

    /// <summary>Blockchain network, e.g., <c>ETHEREUM</c>.</summary>
    [JsonProperty("network")]
    public string? Network { get; set; }

    /// <summary>Blockchain wallet address of the beneficiary. Sending stablecoins to an incorrect wallet address or unsupported network will result in the irreversible loss of funds. Always verify the recipient wallet address and network before initiating a transfer.</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }
}
