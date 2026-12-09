namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of global account.</summary>
public static class GlobalAccountClientStatus
{
    public const string Active = "ACTIVE";

    public const string Closed = "CLOSED";

    public const string Processing = "PROCESSING";

    public const string Failed = "FAILED";
}
