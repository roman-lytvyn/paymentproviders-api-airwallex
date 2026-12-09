using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ListOfTerminal
{
    /// <summary>List items.</summary>
    [JsonProperty("items")]
    public List<Terminal>? Items { get; set; }

    /// <summary>A pointer to the end of the page list used in pagination to retrieve the next page of results. Provide this identifier in the page request parameter in a subsequent call to retrieve the next page of results. The value will be null for the last page.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>A pointer to the start of the page list used in pagination to retrieve the previous page of results. Provide this identifier in the page request parameter in a subsequent call to retrieve the previous page of results. The value will be null for the first page.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
