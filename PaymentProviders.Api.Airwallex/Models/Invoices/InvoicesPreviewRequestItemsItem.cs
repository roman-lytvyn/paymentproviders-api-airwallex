using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicesPreviewRequestItemsItem
{
    /// <summary>Discounts applied to this item before subscription discounts. Supports one discount. An empty list removes existing item discounts.</summary>
    [JsonProperty("discounts")]
    public List<InvoicesPreviewRequestItemsItemDiscountsItem>? Discounts { get; set; }

    /// <summary>ID of the Price for the item. Its recurring frequency must match the subscription. Exactly one of <c>price_id</c> or <c>rate_card_id</c> is required for a new item; both may be omitted when updating an item by <c>id</c>.</summary>
    [JsonProperty("price_id")]
    public string? PriceId { get; set; }

    /// <summary>The product quantity. Defaults to <c>1</c> for a new item.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>ID of the Rate Card for the item. Mutually exclusive with <c>price_id</c>; exactly one is required for a new item.</summary>
    [JsonProperty("rate_card_id")]
    public string? RateCardId { get; set; }

    /// <summary>Pinned Rate Card version. Required when <c>rate_card_id</c> is provided; omit otherwise.</summary>
    [JsonProperty("rate_card_version")]
    public long? RateCardVersion { get; set; }

    /// <summary>The effective tax percentage for this invoice line item.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }

    /// <summary>ID of the Subscription Item to update or delete. Only applicable when <c>subscription_id</c> is provided. If omitted, adds a new item in the preview.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Set to <c>true</c> to preview deleting the item identified by <c>id</c>. Only applicable when <c>subscription_id</c> is provided. Defaults to <c>false</c>.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>Proration treatment for this item, overriding <c>default_proration_mode</c>. Only applicable when <c>subscription_id</c> is provided.</summary>
    /// <seealso cref="InvoicesPreviewRequestItemsItemProrationMode"/>
    [JsonProperty("proration_mode")]
    public string? ProrationMode { get; set; }

    /// <summary>Custom charge and credit amounts in the billing currency. Required when <c>proration_mode</c> is <c>CUSTOM</c> and must be omitted otherwise. At least one of <c>charge_amount</c> or <c>credit_amount</c> must be provided.</summary>
    [JsonProperty("proration_value")]
    public InvoicesPreviewRequestItemsItemProrationValue? ProrationValue { get; set; }
}
