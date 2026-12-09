using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Definition of a dedicated API endpoint for searching and retrieving the options of a <c>DYNAMIC_SELECT</c> field.</summary>
public class DynamicOptions
{
    /// <summary>An array of request parameters to use in the new API endpoint with definitions.</summary>
    [JsonProperty("query_params")]
    public List<QueryParam>? QueryParams { get; set; }

    /// <summary>Relative URL of the new API endpoint.</summary>
    [JsonProperty("query_url")]
    public string? QueryUrl { get; set; }
}
