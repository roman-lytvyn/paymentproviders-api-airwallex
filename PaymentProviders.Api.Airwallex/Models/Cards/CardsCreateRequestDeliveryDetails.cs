using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Delivery detail of the card. Only available for physical cards.</summary>
public class CardsCreateRequestDeliveryDetails
{
    /// <summary>Optional mobile number for physical card delivery in E.164 format (e.g., +6512345678). Defaults to the cardholder's registered number if not provided. Required for EXPRESS delivery or when the destination country is China.</summary>
    [JsonProperty("mobile_number")]
    public string? MobileNumber { get; set; }

    /// <summary>Customizable options that customers can specify for physical card delivery. The requested delivery mode will be provided on a best-effort basis. <c>MAIL</c>: Delivery of the card is delivered via mail shipment. <c>EXPRESS</c>: Delivery of the card is tracked and delivered via express shipment.</summary>
    [JsonProperty("preferred_delivery_mode")]
    public string? PreferredDeliveryMode { get; set; }
}
