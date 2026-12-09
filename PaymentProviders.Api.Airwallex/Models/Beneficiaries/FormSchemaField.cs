using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FormSchemaField
{
    /// <summary>This flag specifies whether a field should be enabled for end users on the user interface.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>Field attributes define how each field in the form schema can be implemented in a user interface.</summary>
    [JsonProperty("field")]
    public DynamicSelectField? Field { get; set; }

    /// <summary>Parameter path of this field when creating a beneficiary or a transfer, e.g., for the field "first_name", its parameter path would be "beneficiary.first_name"</summary>
    [JsonProperty("path")]
    public string? Path { get; set; }

    /// <summary>Whether this field is required when creating a beneficiary or a transfer.</summary>
    [JsonProperty("required")]
    public bool? Required { get; set; }

    /// <summary>Specifies the field type and the field requirement in regular expression using JSON.</summary>
    [JsonProperty("rule")]
    public Dictionary<string, dynamic>? Rule { get; set; }
}
