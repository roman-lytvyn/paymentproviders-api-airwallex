using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SubscriptionItem
{
    /// <summary>List of the discounts that are applied to the Subscription Item. Discounts of subscription items are applied before the subscription discounts.</summary>
    [JsonProperty("applied_discounts")]
    public List<DiscountResponse>? AppliedDiscounts { get; set; }

    /// <summary>Time when the Subscription Item was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The end time of the current period that the subscription item has been invoiced for.</summary>
    [JsonProperty("current_period_ends_at")]
    public string? CurrentPeriodEndsAt { get; set; }

    /// <summary>The start time of the current period that the subscription item has been invoiced for.</summary>
    [JsonProperty("current_period_starts_at")]
    public string? CurrentPeriodStartsAt { get; set; }

    /// <summary>ID of the Subscription Item object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The price on a Subscription Item. Mutually exclusive with <c>rate_card_version</c>.</summary>
    [JsonProperty("price")]
    public PriceWithProduct? Price { get; set; }

    /// <summary>The quantity of the product.</summary>
    [JsonProperty("quantity")]
    public decimal? Quantity { get; set; }

    /// <summary>The pinned Rate Card Version on a Subscription Item. Mutually exclusive with <c>price</c>.</summary>
    [JsonProperty("rate_card_version")]
    public RateCardVersionWithRateCard? RateCardVersion { get; set; }

    /// <summary>ID of the Subscription object that this Subscription Item belongs to.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>The effective tax percent of this subscription item.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }

    /// <summary>Time when the Subscription Item was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
