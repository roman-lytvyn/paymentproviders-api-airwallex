namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>When relevant, indicates the data type of the field. Applicable when <c>rules_known</c> is true.</summary>
public static class SchemaType
{
    public const string Array = "array";

    public const string Boolean = "boolean";

    public const string Number = "number";

    public const string Object = "object";

    public const string String = "string";

    public const string Date = "date";

    public const string Enum = "enum";
}
