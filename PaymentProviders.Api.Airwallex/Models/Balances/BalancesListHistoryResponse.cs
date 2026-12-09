using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BalancesListHistoryResponse
{
    /// <summary>A flag which identifies whether there are more results in forward direction.</summary>
    [JsonProperty("has_more")]
    public bool? HasMore { get; set; }

    /// <summary>List items.</summary>
    [JsonProperty("items")]
    public List<CoreBankingBalanceHistory>? Items { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve the next page of results. Provide this identifier in the <c>page</c> request parameter in a subsequent call to retrieve the next page of results. The value will be null for the last page.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve the previous page of results. Provide this identifier in the <c>page</c> request parameter in a subsequent call to retrieve the previous page of results. The value will be null for the first page.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
