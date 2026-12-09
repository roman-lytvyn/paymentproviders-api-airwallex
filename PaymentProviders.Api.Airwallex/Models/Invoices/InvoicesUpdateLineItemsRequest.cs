using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicesUpdateLineItemsRequest
{
    /// <summary>List of Invoice Line Item to be updated.</summary>
    [JsonProperty("line_items")]
    public List<InvoicesUpdateLineItemsRequestLineItemsItem>? LineItems { get; set; }
}
