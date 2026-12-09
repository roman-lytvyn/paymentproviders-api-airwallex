using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Purchase order line item.</summary>
public class PurchaseOrderLineItem
{
    /// <summary>Unique identifier of the line item.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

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
    public List<AccountingFieldSelection>? AccountingFieldSelections { get; set; }
}
