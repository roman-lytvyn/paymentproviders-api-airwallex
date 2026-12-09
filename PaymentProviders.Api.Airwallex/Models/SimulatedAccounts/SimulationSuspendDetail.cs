using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationSuspendDetail
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("details")]
    public Dictionary<string, string>? Details { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("suspended_at")]
    public string? SuspendedAt { get; set; }
}
