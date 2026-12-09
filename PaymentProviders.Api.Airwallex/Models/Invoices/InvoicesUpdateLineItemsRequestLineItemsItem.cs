using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicesUpdateLineItemsRequestLineItemsItem
{
    /// <summary>Description of the Invoice Line Item.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Desired set of invoice line item level discounts. If provided, replaces all existing discounts. Currently, only one element is supported.</summary>
    [JsonProperty("discounts")]
    public List<InvoicesUpdateLineItemsRequestLineItemsItemDiscountsItem>? Discounts { get; set; }

    /// <summary>ID of the Invoice Line Item.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The product quantity.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>The effective tax percent of this subscription item.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }
}
