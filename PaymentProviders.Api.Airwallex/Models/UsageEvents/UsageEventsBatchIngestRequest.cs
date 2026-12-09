using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class UsageEventsBatchIngestRequest
{
    /// <summary>List of usage events to ingest. Maximum 10 events per request.</summary>
    [JsonProperty("events")]
    public List<UsageEventsBatchIngestRequestEventsItem>? Events { get; set; }
}
