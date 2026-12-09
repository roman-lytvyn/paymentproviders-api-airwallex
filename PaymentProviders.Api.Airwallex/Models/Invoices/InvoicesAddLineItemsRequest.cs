using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicesAddLineItemsRequest
{
    /// <summary>List of Invoice Line Item to be created.</summary>
    [JsonProperty("line_items")]
    public List<InvoicesAddLineItemsRequestLineItemsItem>? LineItems { get; set; }

    /// <summary>Unique request ID specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
