using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>General risk information about the token.</summary>
public class NonPciRiskInformation
{
    /// <summary>Indicates the wallet providers confidence in the account between 1 to 5, where 5 indicates the most confidence in the account.</summary>
    [JsonProperty("wallet_provider_account_score")]
    public string? WalletProviderAccountScore { get; set; }

    /// <summary>Indicates the wallet providers confidence in the device between 1 to 5, where 5 indicates the most confidence in the device.</summary>
    [JsonProperty("wallet_provider_device_score")]
    public string? WalletProviderDeviceScore { get; set; }
}
