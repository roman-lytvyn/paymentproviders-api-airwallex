using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Shipping information.</summary>
public class PaymentIntentsUpdateRequestOrderShipping
{
    /// <summary>Shipping address.</summary>
    [JsonProperty("address")]
    public PaymentIntentsUpdateRequestOrderShippingAddress? Address { get; set; }

    /// <summary>Shipping fee amount. The currency is the same as transaction currency.</summary>
    [JsonProperty("fee_amount")]
    public decimal? FeeAmount { get; set; }

    /// <summary>First name of the recipient. Maximum of 128 characters.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the recipient. Maximum of 128 characters.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Phone number of the recipient. Maximum of 50 characters.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Name of the shipping company. Maximum of 100 characters.</summary>
    [JsonProperty("shipping_company")]
    public string? ShippingCompany { get; set; }

    /// <summary>Use if customer chose to deliver the item at a later time. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("shipping_delayed_at")]
    public string? ShippingDelayedAt { get; set; }

    /// <summary>Shipping method for the product. Maximum of 128 characters.</summary>
    [JsonProperty("shipping_method")]
    public string? ShippingMethod { get; set; }

    /// <summary>Tracking number of the shipment. Maximum of 100 characters.</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    /// <summary>URL where the customer can track the shipment. Maximum of 1024 characters.</summary>
    [JsonProperty("tracking_url")]
    public string? TrackingUrl { get; set; }
}
