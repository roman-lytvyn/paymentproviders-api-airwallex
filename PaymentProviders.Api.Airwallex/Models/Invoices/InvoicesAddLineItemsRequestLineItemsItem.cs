using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicesAddLineItemsRequestLineItemsItem
{
    /// <summary>Description of the Invoice Line Item.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>A list of discounts to be applied to the invoice line item. Discounts of invoice line items are applied before invoice discounts. Currently, only one element is supported.</summary>
    [JsonProperty("discounts")]
    public List<InvoicesAddLineItemsRequestLineItemsItemDiscountsItem>? Discounts { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>One-time price definition following the same schema as the Price resource. Exactly one of <c>price_id</c> or <c>price</c> is required.</summary>
    [JsonProperty("price")]
    public InvoicesAddLineItemsRequestLineItemsItemPrice? Price { get; set; }

    /// <summary>ID of the price object. Exactly one of <c>price</c> or <c>price_id</c> is required.</summary>
    [JsonProperty("price_id")]
    public string? PriceId { get; set; }

    /// <summary>The product quantity.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>The effective tax percent of this subscription item.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }
}
