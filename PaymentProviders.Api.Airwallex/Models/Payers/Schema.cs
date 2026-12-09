using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Schema
{
    /// <summary>When dependency error, indicates the field whose value is required to determine this field's schema. Applicable for schema unknown reasons: <c>DEPENDENCY_NOT_PROVIDED</c>, <c>DEPENDENCY_INVALID</c>. *[test-only]*: This field is for integration debugging purposes only and should not be used in production flows. It may be removed in future as a backwards-compatible change.</summary>
    [JsonProperty("depends_on")]
    public string? DependsOn { get; set; }

    /// <summary>When schema known, indicates whether the field is relevant in this scenario. This can be used to determine whether to display the field in the user interface. Applicable when <c>rules_known</c> is true.</summary>
    [JsonProperty("relevant")]
    public bool? Relevant { get; set; }

    /// <summary>When relevant, indicates whether the field is mandatory (true) or optional (false). Applicable when <c>relevant</c> is true.</summary>
    [JsonProperty("required")]
    public bool? Required { get; set; }

    /// <summary>Indicates whether the schema could be determined for this field. If false, refer to <c>schema_unknown_reason</c>.</summary>
    [JsonProperty("rules_known")]
    public bool? RulesKnown { get; set; }

    /// <summary>When relevant, indicates that this field is only used for specifying options during schema retrieval. These options are generally implied during creation requests. E.g. <c>locked_amount</c> is a decision field that specifies whether to use source amount or payment amount. Applicable when <c>relevant</c> is true.</summary>
    [JsonProperty("schema_input_only")]
    public bool? SchemaInputOnly { get; set; }

    /// <summary>When schema rules are unknown, provides the reason why. Applicable when <c>rules_known</c> is false. *[test-only]*: This field is for integration debugging purposes only and should not be used in production flows. It may be removed in future as a backwards-compatible change.</summary>
    /// <seealso cref="SchemaSchemaUnknownReason"/>
    [JsonProperty("schema_unknown_reason")]
    public string? SchemaUnknownReason { get; set; }

    /// <summary>When relevant, indicates the data type of the field. Applicable when <c>rules_known</c> is true.</summary>
    /// <seealso cref="SchemaType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>When relevant, provides the rules this field must pass to be valid. These include both textual descriptions and data, allowing for displaying rules/errors, client side validation, dropdown values, client side masking, etc. Applicable when <c>relevant</c> is true.</summary>
    [JsonProperty("validation_functions")]
    public List<ValidationFunction>? ValidationFunctions { get; set; }
}
