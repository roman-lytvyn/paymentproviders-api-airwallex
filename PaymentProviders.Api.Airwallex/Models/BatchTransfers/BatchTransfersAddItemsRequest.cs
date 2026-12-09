using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BatchTransfersAddItemsRequest
{
    /// <summary>A list of batch items to be added, you may add 100 items at a time and add up to a maximum of 1000 items per batch transfer.</summary>
    [JsonProperty("items")]
    public List<BatchTransfersAddItemsRequestItemsItem>? Items { get; set; }
}
