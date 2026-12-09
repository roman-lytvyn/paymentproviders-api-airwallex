using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Matching details between the dispute and the related order.</summary>
public class MatchResults
{
    /// <summary>Whether the payment amount is the same.</summary>
    [JsonProperty("same_amount")]
    public bool? SameAmount { get; set; }

    /// <summary>Whether the customer device id or fingerprint is the same.</summary>
    [JsonProperty("same_device_id")]
    public bool? SameDeviceId { get; set; }

    /// <summary>Whether the customer email address is the same.</summary>
    [JsonProperty("same_email_address")]
    public bool? SameEmailAddress { get; set; }

    /// <summary>Whether the customer fingerprint is the same.</summary>
    [JsonProperty("same_fingerprint")]
    public bool? SameFingerprint { get; set; }

    /// <summary>Whether the customer ip address is the same.</summary>
    [JsonProperty("same_ip_address")]
    public bool? SameIpAddress { get; set; }

    /// <summary>Whether the payment method is the same.</summary>
    [JsonProperty("same_payment_method")]
    public bool? SamePaymentMethod { get; set; }

    /// <summary>Whether the shipping address is the same.</summary>
    [JsonProperty("same_shipping_address")]
    public bool? SameShippingAddress { get; set; }
}
