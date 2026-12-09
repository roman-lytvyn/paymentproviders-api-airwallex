using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedTerminalsTurnOnRequest
{
    /// <summary>Terminal unique identifier.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }
}
