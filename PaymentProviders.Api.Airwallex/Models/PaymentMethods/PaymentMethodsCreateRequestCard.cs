using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Card information. This must be provided if <c>type</c> is set to <c>card</c>.</summary>
public class PaymentMethodsCreateRequestCard
{
    /// <summary>Additional information of external network token requestor. Should be provided when number_type is <c>EXTERNAL_NETWORK_TOKEN</c>.</summary>
    [JsonProperty("additional_info")]
    public PaymentMethodsCreateRequestCardAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Billing information.</summary>
    [JsonProperty("billing")]
    public PaymentMethodsCreateRequestCardBilling? Billing { get; set; }

    /// <summary>Two digit number representing the card’s expiration month.</summary>
    [JsonProperty("expiry_month")]
    public string? ExpiryMonth { get; set; }

    /// <summary>Four digit number representing the card’s expiration year.</summary>
    [JsonProperty("expiry_year")]
    public string? ExpiryYear { get; set; }

    /// <summary>Card holder name. Maximum length is 128.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Card number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Type of the number. One of <c>PAN</c>, <c>EXTERNAL_NETWORK_TOKEN</c>. Default: <c>PAN</c>.</summary>
    [JsonProperty("number_type")]
    public string? NumberType { get; set; }
}
