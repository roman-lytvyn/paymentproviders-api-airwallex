using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CursorPaginationClientApiResponseInvoiceItem
{
    /// <summary>Paged results.</summary>
    [JsonProperty("items")]
    public List<InvoiceItem>? Items { get; set; }

    /// <summary>The page cursor used for searching after page.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>The page cursor used for search before page.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
