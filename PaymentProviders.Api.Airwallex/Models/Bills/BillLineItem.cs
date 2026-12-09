using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Individual line item on a bill, representing a specific product or service with its own amount and accounting categorization.</summary>
public class BillLineItem
{
    /// <summary>Unique identifier of the line item.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unit price of the line item.</summary>
    [JsonProperty("unit_price")]
    public string? UnitPrice { get; set; }

    /// <summary>Quantity of the line item.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>Description of the line item.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Total amount for this line item.</summary>
    [JsonProperty("total_amount")]
    public string? TotalAmount { get; set; }

    /// <summary>Tax amount for this line item.</summary>
    [JsonProperty("tax_amount")]
    public string? TaxAmount { get; set; }

    /// <summary>List of accounting fields selected for the line item.</summary>
    [JsonProperty("accounting_field_selections")]
    public List<AccountingFieldSelection>? AccountingFieldSelections { get; set; }

    /// <summary>Unique identifier of the purchase order line item associated with this bill line item.</summary>
    [JsonProperty("purchase_order_line_item_id")]
    public string? PurchaseOrderLineItemId { get; set; }
}
