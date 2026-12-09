namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The type of error. This determines the relevance of other error data fields. Error code - Description; MISSING_REQUIRED_VALUE - The field is required but was not supplied; FAILED_VALIDATION_FUNCTIONS - The supplied value failed one or more validation rules. Refer to <c>validation_functions</c>; INVALID_TYPE - The supplied value is not the correct data type. Refer to <c>expected_type</c>; IRRELEVANT_VALUE - An irrelevant field was supplied, e.g. company name for personal beneficiary; MISSING_DECISION_VALUE - The value of this field could not be implied from other supplied fields; SCHEMA_UNKNOWN - The schema for this field could not be determined. Refer to <c>schema_unknown_reason</c>; INTERNAL_ERROR - An unexpected internal problem has occurred. Please advise support if persists. - ;</summary>
public static class FieldValidationErrorCode
{
    public const string InternalError = "INTERNAL_ERROR";

    public const string InvalidType = "INVALID_TYPE";

    public const string IrrelevantValue = "IRRELEVANT_VALUE";

    public const string MissingDecisionValue = "MISSING_DECISION_VALUE";

    public const string MissingRequiredValue = "MISSING_REQUIRED_VALUE";

    public const string SchemaUnknown = "SCHEMA_UNKNOWN";

    public const string FailedValidationFunctions = "FAILED_VALIDATION_FUNCTIONS";

    public const string ErrorValidationFailed = "ERROR_VALIDATION_FAILED";

    public const string ProviderVerificationFailed = "PROVIDER_VERIFICATION_FAILED";
}
