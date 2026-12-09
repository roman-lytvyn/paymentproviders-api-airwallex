using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicesDeleteLineItemsRequest
{
    /// <summary>List of Invoice Line Item IDs to be deleted.</summary>
    [JsonProperty("line_item_ids")]
    public List<string>? LineItemIds { get; set; }
}
