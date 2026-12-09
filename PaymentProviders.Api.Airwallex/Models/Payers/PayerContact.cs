using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PayerContact
{
    /// <summary>id used to uniquely identify this payer contact on the Airwallex platform.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Nickname of the payer.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>Details of the payer.</summary>
    [JsonProperty("payer")]
    public PayoutsPayer? Payer { get; set; }
}
