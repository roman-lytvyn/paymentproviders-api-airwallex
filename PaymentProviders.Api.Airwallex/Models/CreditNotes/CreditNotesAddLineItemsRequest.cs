using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreditNotesAddLineItemsRequest
{
    /// <summary>A list of credit note line items to be added, you may add 100 items at a time and add up to a maximum of 1000 items per credit note.</summary>
    [JsonProperty("line_items")]
    public List<CreditNotesAddLineItemsRequestLineItemsItem>? LineItems { get; set; }

    /// <summary>Unique request ID specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
