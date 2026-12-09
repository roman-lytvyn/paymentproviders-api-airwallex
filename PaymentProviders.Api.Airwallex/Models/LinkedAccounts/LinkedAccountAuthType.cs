namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The type of verification that has been generated.</summary>
public static class LinkedAccountAuthType
{
    public const string Plaid = "PLAID";

    public const string Truelayer = "TRUELAYER";

    public const string Egiro = "EGIRO";

    public const string Basiq = "BASIQ";
}
