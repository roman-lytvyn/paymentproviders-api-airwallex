namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The verification type that was used for your Linked Account.</summary>
public static class LinkedAccountsCompleteAuthRequestType
{
    public const string Plaid = "PLAID";

    public const string Truelayer = "TRUELAYER";

    public const string Egiro = "EGIRO";

    public const string Basiq = "BASIQ";
}
