using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ErrorDetails
{
    /// <summary>Unique numeric identifier of the specific validation error encountered.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Additional parsable information relating to the specific validation error where applicable, e.g. minimum and maximum character length.</summary>
    [JsonProperty("params")]
    public Dictionary<string, dynamic>? Params { get; set; }

    /// <summary>The specific field within the request that has failed.</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }
}
