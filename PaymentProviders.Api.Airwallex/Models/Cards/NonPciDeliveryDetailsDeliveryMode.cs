namespace PaymentProviders.Api.Airwallex.Models;

/// <summary><c>MAIL</c>: Delivery of the card is delivered via mail shipment. Tracking may or may not be provided. <c>EXPRESS</c>: Delivery of the card is tracked and delivered via express shipment. A tracking_link will always be provided.</summary>
public static class NonPciDeliveryDetailsDeliveryMode
{
    public const string Mail = "MAIL";

    public const string Express = "EXPRESS";

    public const string Unknown = "UNKNOWN";
}
