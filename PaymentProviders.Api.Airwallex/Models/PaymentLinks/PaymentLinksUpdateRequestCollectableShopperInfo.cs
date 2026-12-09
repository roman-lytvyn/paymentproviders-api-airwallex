using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Every payment link requires the shopper to enter their name and email address. Additionally, you can request information for the following fields on each payment link.</summary>
public class PaymentLinksUpdateRequestCollectableShopperInfo
{
    /// <summary>Defaults to <c>false</c>. If true, the shopper is required to input their billing address.</summary>
    [JsonProperty("billing_address")]
    public bool? BillingAddress { get; set; }

    /// <summary>Defaults to <c>true</c>. This is an optional field for the shopper to leave a message with their payment.</summary>
    [JsonProperty("message")]
    public bool? Message { get; set; }

    /// <summary>Defaults to <c>false</c>. If true, the shopper is required to input their phone number.</summary>
    [JsonProperty("phone_number")]
    public bool? PhoneNumber { get; set; }

    /// <summary>Defaults to <c>false</c>. If true, the shopper is required to input a reference.</summary>
    [JsonProperty("reference")]
    public bool? Reference { get; set; }

    /// <summary>Defaults to <c>false</c>. If true, the shopper is required to input their shipping address.</summary>
    [JsonProperty("shipping_address")]
    public bool? ShippingAddress { get; set; }
}
