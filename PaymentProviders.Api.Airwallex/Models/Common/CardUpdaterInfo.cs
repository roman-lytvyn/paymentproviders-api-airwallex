using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Specifies if card information got updated.</summary>
public class CardUpdaterInfo
{
    /// <summary>Expiry was updated (true or false).</summary>
    [JsonProperty("expiry_updated")]
    public bool? ExpiryUpdated { get; set; }

    /// <summary>Account number was updated (true or false).</summary>
    [JsonProperty("number_updated")]
    public bool? NumberUpdated { get; set; }
}
