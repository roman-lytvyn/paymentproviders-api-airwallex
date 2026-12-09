namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The outcome of a 3D Secure authentication process, which verifies the identity of a cardholder during an online purchase. Possible enum values:</summary>
public static class ConnectedAccountTransfersCreateRequestAdditionalInfoCardPaymentDataThreeDsecureOutcome
{
    public const string Attempted = "ATTEMPTED";

    public const string Authenticated = "AUTHENTICATED";

    public const string Failed = "FAILED";

    public const string NotApplicable = "NOT_APPLICABLE";

    public const string NotRequested = "NOT_REQUESTED";
}
