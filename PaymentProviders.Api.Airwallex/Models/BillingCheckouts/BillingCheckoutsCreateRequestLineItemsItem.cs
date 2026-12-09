using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BillingCheckoutsCreateRequestLineItemsItem
{
    /// <summary>List of discounts to be applied to the line items. Discounts of line items are applied before subscription or invoice discounts. Currently, only one element is supported.</summary>
    [JsonProperty("discounts")]
    public List<BillingCheckoutsCreateRequestLineItemsItemDiscountsItem>? Discounts { get; set; }

    /// <summary>One-time price definition following the same schema as the Price resource. Exactly one of <c>price_id</c> or <c>price</c> is required. Only applicable to <c>PAYMENT</c> mode.</summary>
    [JsonProperty("price")]
    public BillingCheckoutsCreateRequestLineItemsItemPrice? Price { get; set; }

    /// <summary>ID of the Price object. Exactly one of <c>price_id</c>, <c>price</c>, or <c>rate_card_id</c> is required.</summary>
    [JsonProperty("price_id")]
    public string? PriceId { get; set; }

    /// <summary>The quantity of the line item being purchased. Defaults to <c>1</c>.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>ID of the Rate Card object. Exactly one of <c>price_id</c>, <c>price</c>, or <c>rate_card_id</c> is required. Only applicable to <c>SUBSCRIPTION</c> mode.</summary>
    [JsonProperty("rate_card_id")]
    public string? RateCardId { get; set; }

    /// <summary>Pinned Rate Card version number. Required when <c>rate_card_id</c> is set.</summary>
    [JsonProperty("rate_card_version")]
    public long? RateCardVersion { get; set; }

    /// <summary>The effective tax percent of this line item.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }
}
