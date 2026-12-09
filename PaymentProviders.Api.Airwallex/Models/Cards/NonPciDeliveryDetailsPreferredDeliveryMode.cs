namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The delivery mode customer selected when the Create Card API is called.</summary>
public static class NonPciDeliveryDetailsPreferredDeliveryMode
{
    public const string Mail = "MAIL";

    public const string Express = "EXPRESS";

    public const string Unknown = "UNKNOWN";
}
