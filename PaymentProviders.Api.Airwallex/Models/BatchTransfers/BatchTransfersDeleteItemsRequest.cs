using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BatchTransfersDeleteItemsRequest
{
    /// <summary>A list of batch item ids to be deleted.</summary>
    [JsonProperty("item_ids")]
    public List<string>? ItemIds { get; set; }
}
