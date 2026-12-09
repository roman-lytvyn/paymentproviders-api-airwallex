using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CursorPaginationClientApiResponseCreditNoteLineItem
{
    /// <summary>Paged results.</summary>
    [JsonProperty("items")]
    public List<CreditNoteLineItem>? Items { get; set; }

    /// <summary>The page cursor used for searching after page.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>The page cursor used for search before page.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
