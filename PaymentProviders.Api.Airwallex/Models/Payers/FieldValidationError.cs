using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FieldValidationError
{
    /// <summary>The type of error. This determines the relevance of other error data fields. Error code - Description; MISSING_REQUIRED_VALUE - The field is required but was not supplied; FAILED_VALIDATION_FUNCTIONS - The supplied value failed one or more validation rules. Refer to <c>validation_functions</c>; INVALID_TYPE - The supplied value is not the correct data type. Refer to <c>expected_type</c>; IRRELEVANT_VALUE - An irrelevant field was supplied, e.g. company name for personal beneficiary; MISSING_DECISION_VALUE - The value of this field could not be implied from other supplied fields; SCHEMA_UNKNOWN - The schema for this field could not be determined. Refer to <c>schema_unknown_reason</c>; INTERNAL_ERROR - An unexpected internal problem has occurred. Please advise support if persists. - ;</summary>
    /// <seealso cref="FieldValidationErrorCode"/>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>A display-friendly description of the error code. E.g. "This field is required"</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>A list of error detail, supporting validation revamp response standard.</summary>
    [JsonProperty("error_details")]
    public List<ErrorDetail>? ErrorDetails { get; set; }

    /// <summary>The data type that should have been supplied. Relevant for error codes: <c>INVALID_TYPE</c>.</summary>
    /// <seealso cref="FieldValidationErrorExpectedType"/>
    [JsonProperty("expected_type")]
    public string? ExpectedType { get; set; }

    /// <summary>The field whose value is required to determine this field's schema. Relevant for schema unknown reasons: <c>DEPENDENCY_NOT_PROVIDED</c>, <c>DEPENDENCY_INVALID</c>. *[test-only]*: This field is for integration debugging purposes only and should not be used in production flows. It may be removed in future as a backwards-compatible change.</summary>
    [JsonProperty("schema_depends_on")]
    public string? SchemaDependsOn { get; set; }

    /// <summary>When schema rules are unknown, provides the reason why. Relevant for error codes: <c>SCHEMA_UNKNOWN</c>. *[test-only]*: This field is for integration debugging purposes only and should not be used in production flows. It may be removed in future as a backwards-compatible change.</summary>
    /// <seealso cref="FieldValidationErrorSchemaUnknownReason"/>
    [JsonProperty("schema_unknown_reason")]
    public string? SchemaUnknownReason { get; set; }

    /// <summary>A list of the validation functions which failed, including display-friendly descriptions and structured data for custom translation. Relevant for error codes: <c>FAILED_VALIDATION_FUNCTIONS</c>.</summary>
    [JsonProperty("validation_functions")]
    public List<ValidationFunction>? ValidationFunctions { get; set; }

    /// <summary>The supplied value. Relevant for error codes: <c>INVALID_TYPE</c>, <c>IRRELEVANT_VALUE</c>, <c>SCHEMA_UNKNOWN</c>, <c>FAILED_VALIDATION_FUNCTIONS</c>.</summary>
    [JsonProperty("value")]
    public Dictionary<string, dynamic>? Value { get; set; }
}
