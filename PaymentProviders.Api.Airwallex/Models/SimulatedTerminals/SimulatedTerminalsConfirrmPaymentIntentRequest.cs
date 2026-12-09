using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedTerminalsConfirrmPaymentIntentRequest
{
    /// <summary>Payment scenario name. You can retrieve supported values using the List payment scenarios API (/api/v1/simulation/pa/pos/terminals/payment_scenarios).</summary>
    [JsonProperty("payment_scenario_name")]
    public string? PaymentScenarioName { get; set; }

    /// <summary>Terminal unique identifier.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }
}
