namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of verification used to link your external account.</summary>
public static class LinkedAccountsCreateRequestPreferredVerificationType
{
    public const string MicroDeposit = "MICRO_DEPOSIT";

    public const string PlatformEndorsement = "PLATFORM_ENDORSEMENT";

    public const string Plaid = "PLAID";

    public const string Truelayer = "TRUELAYER";

    public const string Egiro = "EGIRO";

    public const string Mandate = "MANDATE";

    public const string Basiq = "BASIQ";
}
