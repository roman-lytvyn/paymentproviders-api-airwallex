using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreateScaleReportRes
{
    /// <summary>Airwallex-generated unique identifier for the report.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
