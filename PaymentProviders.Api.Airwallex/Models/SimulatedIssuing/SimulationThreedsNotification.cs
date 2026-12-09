using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationThreedsNotification
{
    /// <summary>Notification Status.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
