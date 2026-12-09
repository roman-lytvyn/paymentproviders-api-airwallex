using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreditNotesAddLineItemsRequestLineItemsItem
{
    /// <summary>The amount of the credit note line item. You can specify either the <c>amount</c> directly, or the pair of <c>quantity</c> and <c>unit_amount</c>. When the <c>invoice_line_item_id</c> is null, this amount is proportionally distributed across all invoice line items based on their <c>remaining_creditable_amount</c>.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Description of the line item being credited.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>ID of the Invoice Line Item.</summary>
    [JsonProperty("invoice_line_item_id")]
    public string? InvoiceLineItemId { get; set; }

    /// <summary>A unique identifier that groups all related line items from a single tiered price. Used to credit by group instead of by individual line item. Mutually exclusive with <c>invoice_line_item_id</c>. When specified, <c>invoice_line_item_id</c>, <c>amount</c>, and <c>unit_amount</c> must be null. A single request cannot include both an <c>invoice_line_item_group_id</c> and any of its constituent <c>invoice_line_item_id</c>s. For <c>GRADUATED</c> prices, the credit amount is recalculated based on the remaining quantity. If the adjusted quantity no longer reaches a tier, associated fees (including flat fees) are automatically credited. For <c>VOLUME</c> prices, no tier adjustment is applied.</summary>
    [JsonProperty("invoice_line_item_group_id")]
    public string? InvoiceLineItemGroupId { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The number of units of product being credited.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>Whether the <c>amount</c> or <c>unit_amount</c> are inclusive of taxes or exclusive of taxes. Only can set the value to true for <c>unit_amount</c> when the price of the associated invoice line item is also tax inclusive. Defaults to false.</summary>
    [JsonProperty("tax_included")]
    public bool? TaxIncluded { get; set; }

    /// <summary>The amount to be credited per product unit. This <c>unit_amount</c> will be multiplied by the <c>quantity</c> to get the full amount to credit for this line item. You can specify either the <c>amount</c> directly, or the pair of <c>quantity</c> and <c>unit_amount</c>. Only applicable when the <c>invoice_line_item_id</c> is not null. Defaults to the unit amount of the invoice line item when <c>quantity</c> is provided.</summary>
    [JsonProperty("unit_amount")]
    public decimal? UnitAmount { get; set; }
}
