using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class IssuingPciExpirationDate
{
    /// <summary>Expiry month of the provisioned token.</summary>
    [JsonProperty("month")]
    public string? Month { get; set; }

    /// <summary>Expiry year of the provisioned token.</summary>
    [JsonProperty("year")]
    public string? Year { get; set; }
}
