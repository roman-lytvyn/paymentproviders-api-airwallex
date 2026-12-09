using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SubscriptionsCreateRequestItemsItem
{
    /// <summary>List of discounts to be applied to the Subscription Item. Discounts of subscription items are applied before subscription discounts. Currently, only one element is supported.</summary>
    [JsonProperty("discounts")]
    public List<SubscriptionsCreateRequestItemsItemDiscountsItem>? Discounts { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>One-time price definition following the same schema as the Price resource. Exactly one of <c>price_id</c>, <c>price</c>, or <c>rate_card_id</c> is required.</summary>
    [JsonProperty("price")]
    public SubscriptionsCreateRequestItemsItemPrice? Price { get; set; }

    /// <summary>ID of the Price subscribed by the customer. All Prices in the subscription must have recurring frequencies that are compatible - meaning they must be exact multiples or divisors of one another (e.g., <c>1 MONTH</c> and <c>1 YEAR</c> are compatible; <c>1 WEEK</c> and <c>1 MONTH</c> are not). Exactly one of <c>price_id</c>, <c>price</c>, or <c>rate_card_id</c> is required.</summary>
    [JsonProperty("price_id")]
    public string? PriceId { get; set; }

    /// <summary>The quantity of the product. Defaults to <c>1</c>.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>ID of a Rate Card object. Exactly one of <c>price_id</c>, <c>price</c>, or <c>rate_card_id</c> is required.</summary>
    [JsonProperty("rate_card_id")]
    public string? RateCardId { get; set; }

    /// <summary>Pinned Rate Card version number. Required when <c>rate_card_id</c> is set.</summary>
    [JsonProperty("rate_card_version")]
    public long? RateCardVersion { get; set; }

    /// <summary>The effective tax percent of this subscription item.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }
}
