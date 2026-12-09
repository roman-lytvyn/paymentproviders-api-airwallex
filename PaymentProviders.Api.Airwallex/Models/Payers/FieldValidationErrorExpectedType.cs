namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The data type that should have been supplied. Relevant for error codes: <c>INVALID_TYPE</c>.</summary>
public static class FieldValidationErrorExpectedType
{
    public const string Array = "array";

    public const string Boolean = "boolean";

    public const string Number = "number";

    public const string Object = "object";

    public const string String = "string";

    public const string Date = "date";

    public const string Enum = "enum";
}
