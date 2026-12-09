using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Location data.</summary>
public class PaymentConsentsVerifyRequestDeviceDataLocation
{
    /// <summary>Latitude.</summary>
    [JsonProperty("lat")]
    public string? Lat { get; set; }

    /// <summary>Longitude.</summary>
    [JsonProperty("lon")]
    public string? Lon { get; set; }
}
