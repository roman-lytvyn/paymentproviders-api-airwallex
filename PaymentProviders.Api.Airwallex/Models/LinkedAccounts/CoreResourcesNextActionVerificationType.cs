namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The verification type that should be taken to refresh the Linked Account authentication.</summary>
public static class CoreResourcesNextActionVerificationType
{
    public const string Plaid = "PLAID";

    public const string Truelayer = "TRUELAYER";

    public const string Egiro = "EGIRO";

    public const string Basiq = "BASIQ";
}
