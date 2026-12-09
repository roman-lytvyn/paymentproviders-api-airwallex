namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The payment method used for this transaction. Possible enum values:</summary>
public static class ConnectedAccountTransfersCreateRequestAdditionalInfoCardPaymentDataPaymentMethod
{
    public const string ApplePay = "APPLE_PAY";

    public const string GooglePay = "GOOGLE_PAY";

    public const string CardOnFile = "CARD_ON_FILE";
}
