using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvalidConversionDate
{
    /// <summary>The invalid conversion date.</summary>
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>Reason as to why the date is invalid.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
