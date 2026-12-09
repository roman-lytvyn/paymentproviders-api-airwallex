namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The verification type for your external account.</summary>
public static class CandidateAccountType
{
    public const string Plaid = "PLAID";

    public const string Truelayer = "TRUELAYER";

    public const string Egiro = "EGIRO";

    public const string Basiq = "BASIQ";
}
