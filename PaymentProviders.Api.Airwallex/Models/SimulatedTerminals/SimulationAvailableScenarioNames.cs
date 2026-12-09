using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationAvailableScenarioNames
{
    /// <summary>All available payment scenarios.</summary>
    [JsonProperty("items")]
    public List<SimulationPaymentScenario>? Items { get; set; }
}
