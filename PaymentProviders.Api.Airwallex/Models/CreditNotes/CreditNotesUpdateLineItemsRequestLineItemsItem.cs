using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreditNotesUpdateLineItemsRequestLineItemsItem
{
    /// <summary>The amount of the credit note line item. Only applicable when both the <c>unit_amount</c> and <c>quantity</c> are null.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Description of the line item being credited.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>ID of the credit note line item object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The number of units of product being credited.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>Whether the <c>amount</c> or <c>unit_amount</c> are inclusive of taxes or exclusive of taxes.</summary>
    [JsonProperty("tax_included")]
    public bool? TaxIncluded { get; set; }

    /// <summary>The amount to be credited per product unit. This <c>unit_amount</c> will be multiplied by the <c>quantity</c> to get the full amount to credit for this line item.</summary>
    [JsonProperty("unit_amount")]
    public decimal? UnitAmount { get; set; }
}
