using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Response containing list of program transactions.</summary>
public class GetProgramTransactions
{
    /// <summary>Array of program transactions.</summary>
    [JsonProperty("items")]
    public List<ProgramTransaction>? Items { get; set; }

    /// <summary>A marker for retrieving the next page of results. Include this value in the <c>page</c> request parameter to retrieve subsequent pages.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>A marker for retrieving the previous page of results. Include this value in the <c>page</c> request parameter to retrieve previous pages.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
