using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciCardVersion
{
    /// <summary>Masked card number of this version.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>Card status of this version. See Card Status for definitions.</summary>
    /// <seealso cref="CardStatus"/>
    [JsonProperty("card_status")]
    public string? CardStatus { get; set; }

    /// <summary>Version Id which uniquely identifies this card version object.</summary>
    [JsonProperty("card_version")]
    public long? CardVersion { get; set; }

    /// <summary>Creation time of the card version.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
