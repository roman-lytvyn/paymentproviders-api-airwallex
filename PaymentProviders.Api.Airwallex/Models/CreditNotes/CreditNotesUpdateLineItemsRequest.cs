using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreditNotesUpdateLineItemsRequest
{
    /// <summary>A list of credit note line items to be updated, you may update 100 items at a time.</summary>
    [JsonProperty("line_items")]
    public List<CreditNotesUpdateLineItemsRequestLineItemsItem>? LineItems { get; set; }
}
