using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Bill line item request.</summary>
public class BillsCreateRequestLineItemsItem
{
    /// <summary>Description of the line item.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Quantity of the line item.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>Unit price of the line item (tax-exclusive). Tax is applied separately based on the selected tax rate.</summary>
    [JsonProperty("unit_price")]
    public string? UnitPrice { get; set; }

    /// <summary>List of accounting fields selected for the line item.</summary>
    [JsonProperty("accounting_field_selections")]
    public List<BillsCreateRequestLineItemsItemAccountingFieldSelectionsItem>? AccountingFieldSelections { get; set; }

    /// <summary>Unique identifier of the purchase order line item associated with this bill line item.</summary>
    [JsonProperty("purchase_order_line_item_id")]
    public string? PurchaseOrderLineItemId { get; set; }
}
