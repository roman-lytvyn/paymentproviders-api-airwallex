using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SchemaResult
{
    /// <summary>If the provided request is invalid, provides a map from field path to field validation failure details. Similar to the validation endpoint's response. May be used to both validate existing user form input and retrieve other fields in a single call.</summary>
    [JsonProperty("errors")]
    public Dictionary<string, FieldValidationError>? Errors { get; set; }

    /// <summary>The schema for the given request, as a map from field path to field schema.</summary>
    [JsonProperty("schema")]
    public Dictionary<string, Schema>? Schema { get; set; }
}
