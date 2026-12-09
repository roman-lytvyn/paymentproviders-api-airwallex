using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The digital wallet of the payer.</summary>
public class DepositPayerDigitalWallet
{
    /// <summary>Account holder name of the payer's digital wallet.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Account identifier type of the payer's digital wallet.</summary>
    [JsonProperty("id_type")]
    public string? IdType { get; set; }

    /// <summary>Account identifier value of the payer's digital wallet.</summary>
    [JsonProperty("id_value")]
    public string? IdValue { get; set; }

    /// <summary>Service provider of the payer's digital wallet.</summary>
    [JsonProperty("provider")]
    public string? Provider { get; set; }
}
