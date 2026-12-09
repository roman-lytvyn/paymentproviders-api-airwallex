using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciQueryDispute
{
    /// <summary>array of the TransactionDispute resource.</summary>
    [JsonProperty("items")]
    public List<NonPciTransactionDispute>? Items { get; set; }

    /// <summary>A pointer to the start of the page list used in pagination to retrieve the next page of results.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>A pointer to the end of the page list used in pagination to retrieve the previous page of results.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
