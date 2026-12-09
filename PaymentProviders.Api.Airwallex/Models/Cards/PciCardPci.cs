using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PciCardPci
{
    /// <summary>Card Number.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>Card Verification Value.</summary>
    [JsonProperty("cvv")]
    public string? Cvv { get; set; }

    /// <summary>Card Expiry Month.</summary>
    [JsonProperty("expiry_month")]
    public long? ExpiryMonth { get; set; }

    /// <summary>Card Expiry Year.</summary>
    [JsonProperty("expiry_year")]
    public long? ExpiryYear { get; set; }

    /// <summary>Name printed on card.</summary>
    [JsonProperty("name_on_card")]
    public string? NameOnCard { get; set; }
}
