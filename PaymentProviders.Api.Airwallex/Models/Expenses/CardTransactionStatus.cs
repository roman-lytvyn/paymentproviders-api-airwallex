namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Transaction status.</summary>
public static class CardTransactionStatus
{
    /// <summary>Transaction has been authorized by the card network but not yet settled.</summary>
    public const string Authorized = "AUTHORIZED";

    /// <summary>Transaction has been settled and cleared.</summary>
    public const string Cleared = "CLEARED";

    /// <summary>Transaction has been reversed or refunded.</summary>
    public const string Reversed = "REVERSED";
}
