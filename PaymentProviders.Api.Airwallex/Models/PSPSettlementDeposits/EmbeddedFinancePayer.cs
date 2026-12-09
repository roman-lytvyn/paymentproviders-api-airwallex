using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The Payer provided along with the deposit.</summary>
public class EmbeddedFinancePayer
{
    /// <summary>The name of the payer.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
