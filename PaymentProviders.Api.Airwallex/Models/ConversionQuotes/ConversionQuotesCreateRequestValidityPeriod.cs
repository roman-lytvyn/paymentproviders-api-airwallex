namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The period for which the conversion quote remains valid. If not specified, the default value is <c>HR_1</c>.</summary>
public static class ConversionQuotesCreateRequestValidityPeriod
{
    public const string Hr1 = "HR_1";

    public const string Hr24 = "HR_24";
}
