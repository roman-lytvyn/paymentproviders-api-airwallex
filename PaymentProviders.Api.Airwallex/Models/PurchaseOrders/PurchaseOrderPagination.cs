using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Paginated list of purchase orders.</summary>
public class PurchaseOrderPagination
{
    /// <summary>List of items returned.</summary>
    [JsonProperty("items")]
    public List<SpendPurchaseOrder>? Items { get; set; }

    /// <summary>A pointer to the end of the page list used in pagination to retrieve the next page of results.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>A pointer to the start of the page list use in pagination to retrieve the previous page of results.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
