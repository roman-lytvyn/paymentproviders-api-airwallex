using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SettlementRecordsListResponse
{
    /// <summary>A flag which identifies whether there are more results.</summary>
    [JsonProperty("has_more")]
    public bool? HasMore { get; set; }

    /// <summary>List items.</summary>
    [JsonProperty("items")]
    public List<SettlementRecord>? Items { get; set; }

    /// <summary>Page after.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }
}
