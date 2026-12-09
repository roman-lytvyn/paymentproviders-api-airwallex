using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Information for the <c>LIVENESS</c> type questions.</summary>
public class SimulationLiveness
{
    /// <summary>The status of the liveness verification.</summary>
    /// <seealso cref="SimulationLivenessStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>This URL is used for liveness verification, necessary in certain cases. Ensure recipients open it on their mobile devices, equipped with a valid ID or passport and a working camera. Please note: - If <c>LIVENESS</c> is the only question in the RFI, the <c>Respond to an RFI</c> API does not need a separate call. It will be auto-resolved after verification. - For RFIs with both <c>LIVENESS</c> and other questions, please complete liveness verification before responding to the rest.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
