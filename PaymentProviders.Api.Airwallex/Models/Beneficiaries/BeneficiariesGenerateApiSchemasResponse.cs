using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BeneficiariesGenerateApiSchemasResponse
{
    /// <summary>Condition map specified in the request defines the API schema.</summary>
    [JsonProperty("condition")]
    public BeneficiariesGenerateApiSchemasResponseCondition? Condition { get; set; }

    /// <summary>List of fields in the API schema defined by the condition map.</summary>
    [JsonProperty("fields")]
    public List<ApiSchemaField>? Fields { get; set; }

    /// <summary>Identifier of the API schema.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }
}
