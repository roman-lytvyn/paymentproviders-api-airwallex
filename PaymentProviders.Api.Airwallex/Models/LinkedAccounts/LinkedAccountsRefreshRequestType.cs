namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Specify a verification type for your external bank account.</summary>
public static class LinkedAccountsRefreshRequestType
{
    public const string Plaid = "PLAID";

    public const string Truelayer = "TRUELAYER";

    public const string Egiro = "EGIRO";

    public const string Basiq = "BASIQ";
}
