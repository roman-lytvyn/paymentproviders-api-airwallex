using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BeneficiariesGenerateFormSchemasResponse
{
    /// <summary>Condition map specified in the request defines the form schema.</summary>
    [JsonProperty("condition")]
    public BeneficiariesGenerateFormSchemasResponseCondition? Condition { get; set; }

    /// <summary>List of fields in the form schema defined by the condition map.</summary>
    [JsonProperty("fields")]
    public List<FormSchemaField>? Fields { get; set; }

    /// <summary>Identifier of the form schema.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }
}
