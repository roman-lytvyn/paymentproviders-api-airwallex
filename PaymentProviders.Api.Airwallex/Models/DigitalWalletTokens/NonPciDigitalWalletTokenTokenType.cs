namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The type of this token One of <c>SECURE_ELEMENT</c>, <c>HCE</c>, <c>CARD_ON_FILE</c>, <c>ECOMMERCE</c>, <c>QRC</c>.</summary>
public static class NonPciDigitalWalletTokenTokenType
{
    public const string SecureElement = "SECURE_ELEMENT";

    public const string Hce = "HCE";

    public const string CardOnFile = "CARD_ON_FILE";

    public const string Ecommerce = "ECOMMERCE";

    public const string Qrc = "QRC";

    public const string Unknown = "UNKNOWN";
}
