namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Quote validity period.. The value will default to MIN_1 if not specified.</summary>
public static class Validity
{
    public const string Min1 = "MIN_1";

    public const string Min15 = "MIN_15";

    public const string Min30 = "MIN_30";

    public const string Hr1 = "HR_1";

    public const string Hr4 = "HR_4";

    public const string Hr8 = "HR_8";

    public const string Hr24 = "HR_24";
}
