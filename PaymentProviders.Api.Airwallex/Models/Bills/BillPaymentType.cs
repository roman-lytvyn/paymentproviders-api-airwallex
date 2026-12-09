namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payment method type.</summary>
public static class BillPaymentType
{
    public const string Transfer = "TRANSFER";

    public const string CardTransaction = "CARD_TRANSACTION";

    public const string External = "EXTERNAL";
}
