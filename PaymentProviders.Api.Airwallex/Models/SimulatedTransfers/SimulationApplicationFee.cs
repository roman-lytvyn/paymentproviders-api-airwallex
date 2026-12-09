using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationApplicationFee
{
    /// <summary>The application fee amount.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>The currency of the application fee.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Specify the type of source transaction for this application fee.</summary>
    /// <seealso cref="SourceType"/>
    [JsonProperty("source_type")]
    public string? SourceType { get; set; }
}
