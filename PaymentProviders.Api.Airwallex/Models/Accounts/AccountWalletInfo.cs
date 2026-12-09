using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountWalletInfo
{
    /// <summary>The business name of an Airwallex account.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>A proxy unique identifier consists of 16 digits to represent an Airwallex account.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }
}
