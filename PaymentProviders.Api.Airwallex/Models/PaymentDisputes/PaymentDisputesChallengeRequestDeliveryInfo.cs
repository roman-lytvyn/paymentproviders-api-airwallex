using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The delivery information of goods or services.</summary>
public class PaymentDisputesChallengeRequestDeliveryInfo
{
    /// <summary>The shipping address. Applicable at stage <c>RFI</c>.</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>The date when services or goods are delivered.</summary>
    [JsonProperty("delivered_at")]
    public string? DeliveredAt { get; set; }

    /// <summary>The amount of shipping fee. Applicable at stage <c>RFI</c>. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("fee_amount")]
    public decimal? FeeAmount { get; set; }

    /// <summary>The currency of shipping fee. Applicable at stage <c>RFI</c>. Please refer to supported currencies.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("fee_currency")]
    public string? FeeCurrency { get; set; }

    /// <summary>The recipient's name. Applicable at stage <c>RFI</c>.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The recipient's phone number. Applicable at stage <c>RFI</c>.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The shipping date (the expected delivery date for <c>RFI</c>).</summary>
    [JsonProperty("shipped_at")]
    public string? ShippedAt { get; set; }

    /// <summary>The company name managing this delivery, such as asendia-usa, 4px, and so on.</summary>
    [JsonProperty("shipping_company")]
    public string? ShippingCompany { get; set; }

    /// <summary>The shipping method, such as Priority Mail, Flat rate, and so on. Applicable at stage <c>RFI</c>.</summary>
    [JsonProperty("shipping_method")]
    public string? ShippingMethod { get; set; }

    /// <summary>The shipping status, such as <c>SHIPPED</c>, <c>DELIVERED</c>, and so on. Applicable at stage <c>RFI</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The shipping tracking number.</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }
}
