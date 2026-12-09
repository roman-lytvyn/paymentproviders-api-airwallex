using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Delivery detail of the card. Only available for physical cards.</summary>
public class NonPciDeliveryDetails
{
    /// <summary><c>MAIL</c>: Delivery of the card is delivered via mail shipment. Tracking may or may not be provided. <c>EXPRESS</c>: Delivery of the card is tracked and delivered via express shipment. A tracking_link will always be provided.</summary>
    /// <seealso cref="NonPciDeliveryDetailsDeliveryMode"/>
    [JsonProperty("delivery_mode")]
    public string? DeliveryMode { get; set; }

    /// <summary>Delivery vendor of this card.</summary>
    /// <seealso cref="NonPciDeliveryDetailsDeliveryVendor"/>
    [JsonProperty("delivery_vendor")]
    public string? DeliveryVendor { get; set; }

    /// <summary>The mobile number for the card delivery.</summary>
    [JsonProperty("mobile_number")]
    public string? MobileNumber { get; set; }

    /// <summary>The delivery mode customer selected when the Create Card API is called.</summary>
    /// <seealso cref="NonPciDeliveryDetailsPreferredDeliveryMode"/>
    [JsonProperty("preferred_delivery_mode")]
    public string? PreferredDeliveryMode { get; set; }

    /// <summary>See Delivery Status for definitions.</summary>
    /// <seealso cref="NonPciDeliveryDetailsStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>A brief description of the status.</summary>
    [JsonProperty("status_description")]
    public string? StatusDescription { get; set; }

    /// <summary>Specifies if the delivery of the card is tracked. If <c>true</c>, a tracking link will be provided when status becomes <c>DISPATCHED</c>.</summary>
    [JsonProperty("tracked")]
    public bool? Tracked { get; set; }

    /// <summary>Tracking link of the card.</summary>
    [JsonProperty("tracking_link")]
    public string? TrackingLink { get; set; }

    /// <summary>Delivery tracking number of this card.</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    /// <summary>Last update time of the delivery details.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
