using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CouponsCreateRequest
{
    /// <summary>The fixed amount to deduct when <c>discount_model</c> is <c>FLAT</c>.</summary>
    [JsonProperty("amount_off")]
    public decimal? AmountOff { get; set; }

    /// <summary>The currency of <c>amount_off</c> when <c>discount_model</c> is <c>FLAT</c>.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Description of the coupon providing business context.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Specified how to calculate the discount amount when applied, one of - <c>FLAT</c>: fixed amount off. - <c>PERCENTAGE</c>: percentage off.</summary>
    /// <seealso cref="DiscountModel"/>
    [JsonProperty("discount_model")]
    public string? DiscountModel { get; set; }

    /// <summary>The duration of the coupon to apply, when <c>duration_type</c>is <c>CUSTOM</c>. <c>null</c> if <c>duration_type</c> is <c>ONCE</c> or <c>INDEFINITELY</c>.</summary>
    [JsonProperty("duration")]
    public CouponsCreateRequestDuration? Duration { get; set; }

    /// <summary>Determines how long the coupon's discount remains active after being applied. Possible values: - <c>ONCE</c>: Applies only to the first charge of a subscription or a one-off invoice. - <c>CUSTOM</c>: Applies to all charges within a specified number of billing cycles, as defined by duration. - <c>INDEFINITELY</c>: Applies to all future charges for the subscription until it is removed.</summary>
    [JsonProperty("duration_type")]
    public string? DurationType { get; set; }

    /// <summary>Time after which the coupon can no longer be redeemed.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Name of the coupon.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The percentage between 0 to 100 to be applied to deduct when <c>discount_model</c> is <c>PERCENTAGE</c>.</summary>
    [JsonProperty("percentage_off")]
    public decimal? PercentageOff { get; set; }

    /// <summary>Unique request ID specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
