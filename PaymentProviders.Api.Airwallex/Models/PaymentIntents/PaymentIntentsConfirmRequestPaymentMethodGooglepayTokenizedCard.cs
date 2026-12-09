using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payment data with the tokenized card details.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodGooglepayTokenizedCard
{
    /// <summary>Authentication method.</summary>
    [JsonProperty("authentication_method")]
    public PaymentIntentsConfirmRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethod? AuthenticationMethod { get; set; }

    /// <summary>Device manufacturer identifier.</summary>
    [JsonProperty("device_manufacturer_identifier")]
    public string? DeviceManufacturerIdentifier { get; set; }

    /// <summary>Two digit number representing the card’s expiration month.</summary>
    [JsonProperty("expiry_month")]
    public string? ExpiryMonth { get; set; }

    /// <summary>Four digit number representing the card’s expiration year.</summary>
    [JsonProperty("expiry_year")]
    public string? ExpiryYear { get; set; }

    /// <summary>Cardholder name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Card number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }
}
