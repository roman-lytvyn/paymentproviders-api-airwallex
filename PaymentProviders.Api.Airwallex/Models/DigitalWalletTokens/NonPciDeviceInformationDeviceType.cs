namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of device associated with the token One of <c>MOBILE_PHONE</c>, <c>TABLET</c>, <c>WATCH</c>, <c>MOBILEPHONE_OR_TABLET</c>, <c>PC</c>.</summary>
public static class NonPciDeviceInformationDeviceType
{
    public const string MobilePhone = "MOBILE_PHONE";

    public const string Tablet = "TABLET";

    public const string Watch = "WATCH";

    public const string MobilephoneOrTablet = "MOBILEPHONE_OR_TABLET";

    public const string Pc = "PC";

    public const string Unknown = "UNKNOWN";
}
