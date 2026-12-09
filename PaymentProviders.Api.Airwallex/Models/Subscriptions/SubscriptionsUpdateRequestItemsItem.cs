using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SubscriptionsUpdateRequestItemsItem
{
    /// <summary>If set to true, will delete the specified subscription item.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>List of discounts to be applied to the Subscription Item. Discounts of subscription items are applied before subscription discounts. Currently, only one element is supported.</summary>
    [JsonProperty("discounts")]
    public List<SubscriptionsUpdateRequestItemsItemDiscountsItem>? Discounts { get; set; }

    /// <summary>ID of the Subscription Item to be updated or be deleted. If not provided, a new Subscription Item will be added.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>ID of the Price. Required when adding a new item. You can't update the <c>price_id</c> of the existing item.</summary>
    [JsonProperty("price_id")]
    public string? PriceId { get; set; }

    /// <summary>Specifies how to handle credit and fee prorations for the Subscription Item. This field overrides the <c>default_proration_mode</c> provided in the update request. Defaults to <c>PRORATED</c>.</summary>
    /// <seealso cref="SubscriptionsUpdateRequestItemsItemProrationMode"/>
    [JsonProperty("proration_mode")]
    public string? ProrationMode { get; set; }

    /// <summary>The quantity of the product.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>ID of the Rate Card object. Required when adding a new item. You can't update the <c>rate_card_id</c> of the existing item.</summary>
    [JsonProperty("rate_card_id")]
    public string? RateCardId { get; set; }

    /// <summary>Pinned Rate Card version number. Required when adding a new item with <c>rate_card_id</c>.</summary>
    [JsonProperty("rate_card_version")]
    public long? RateCardVersion { get; set; }

    /// <summary>The effective tax percent of this subscription item.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }

    /// <summary>Custom charge and credit amounts in the billing currency. Required when <c>proration_mode</c> is <c>CUSTOM</c> and must be omitted otherwise. At least one of <c>charge_amount</c> or <c>credit_amount</c> must be provided.</summary>
    [JsonProperty("proration_value")]
    public SubscriptionsUpdateRequestItemsItemProrationValue? ProrationValue { get; set; }
}
