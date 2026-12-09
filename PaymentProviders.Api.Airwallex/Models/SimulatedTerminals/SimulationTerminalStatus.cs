using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationTerminalStatus
{
    /// <summary>Terminal device connection status.</summary>
    /// <seealso cref="SimulationTerminalStatusConnectionStatus"/>
    [JsonProperty("connection_status")]
    public string? ConnectionStatus { get; set; }

    /// <summary>Terminal unique identifier.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }
}
