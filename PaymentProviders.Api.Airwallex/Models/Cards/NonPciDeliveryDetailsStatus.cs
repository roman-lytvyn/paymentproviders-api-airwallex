namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>See Delivery Status for definitions.</summary>
public static class NonPciDeliveryDetailsStatus
{
    public const string Pending = "PENDING";

    public const string Printed = "PRINTED";

    public const string FailedToPrint = "FAILED_TO_PRINT";

    public const string Dispatched = "DISPATCHED";

    public const string InTransit = "IN_TRANSIT";

    public const string OutForDelivery = "OUT_FOR_DELIVERY";

    public const string Delivered = "DELIVERED";

    public const string DeliveryFailed = "DELIVERY_FAILED";

    public const string DeliveryDelayed = "DELIVERY_DELAYED";

    public const string Unknown = "UNKNOWN";
}
