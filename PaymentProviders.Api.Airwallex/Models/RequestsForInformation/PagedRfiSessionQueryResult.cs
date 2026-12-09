using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PagedRfiSessionQueryResult
{
    /// <summary>Paged results.</summary>
    [JsonProperty("items")]
    public List<RfiSession>? Items { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve the next page of results. Provide this identifier in the page request parameter in a subsequent call to retrieve the next page of results. The value will be null for the last page.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve the previous page of results. Provide this identifier in the page request parameter in a subsequent call to retrieve the previous page of results. The value will be null for the first page.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
