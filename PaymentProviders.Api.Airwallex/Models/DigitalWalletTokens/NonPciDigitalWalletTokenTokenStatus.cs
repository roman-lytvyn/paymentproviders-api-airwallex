namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of the token One of <c>ACTIVE</c>, <c>INACTIVE</c>, <c>SUSPENDED</c>, <c>DEACTIVATED</c>.</summary>
public static class NonPciDigitalWalletTokenTokenStatus
{
    public const string Active = "ACTIVE";

    public const string Inactive = "INACTIVE";

    public const string Suspended = "SUSPENDED";

    public const string Deactivated = "DEACTIVATED";

    public const string Unknown = "UNKNOWN";
}
