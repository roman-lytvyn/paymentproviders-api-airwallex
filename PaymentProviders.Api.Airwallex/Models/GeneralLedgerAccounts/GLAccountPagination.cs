using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Paginated list of General Ledger (GL) accounts.</summary>
public class GLAccountPagination
{
    /// <summary>List of general ledger accounts returned.</summary>
    [JsonProperty("items")]
    public List<GLAccount>? Items { get; set; }

    /// <summary>A pointer to the end of the page list used to retrieve the next page of results.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>A pointer to the start of the page list used to retrieve the previous page of results.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
