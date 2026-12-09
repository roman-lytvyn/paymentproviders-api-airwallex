namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>When schema rules are unknown, provides the reason why. Relevant for error codes: <c>SCHEMA_UNKNOWN</c>. *[test-only]*: This field is for integration debugging purposes only and should not be used in production flows. It may be removed in future as a backwards-compatible change.</summary>
public static class FieldValidationErrorSchemaUnknownReason
{
    /// <summary>This field's rules could not be determined, as they depend on another field which was not supplied. Refer to <c>schema_depends_on</c> for the other field's path.</summary>
    public const string DependencyNotProvided = "DEPENDENCY_NOT_PROVIDED";

    /// <summary>This field's rules could not be determined, as they depend on another field whose value is invalid. Refer to <c>schema_depends_on</c> for the other field's path, and check for a validation error reported against it.</summary>
    public const string DependencyInvalid = "DEPENDENCY_INVALID";

    /// <summary>An unexpected internal problem has occurred whilst trying to determine the schema for this field. Please advise support if persists.</summary>
    public const string InternalError = "INTERNAL_ERROR";
}
