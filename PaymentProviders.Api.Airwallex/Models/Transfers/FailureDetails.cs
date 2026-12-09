using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional failure details.</summary>
public class FailureDetails
{
    /// <summary>Failure type.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Detailed reason code.</summary>
    [JsonProperty("reason_codes")]
    public List<string>? ReasonCodes { get; set; }
}
