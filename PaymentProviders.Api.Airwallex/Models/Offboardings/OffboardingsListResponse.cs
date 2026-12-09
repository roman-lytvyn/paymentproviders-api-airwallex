using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class OffboardingsListResponse
{
    /// <summary>Paged results.</summary>
    [JsonProperty("items")]
    public List<EmbeddedFinanceOffboarding>? Items { get; set; }

    /// <summary>The page bookmark used for search the item after the result.</summary>
    [JsonProperty("page_after")]
    public string? PageAfter { get; set; }

    /// <summary>The page bookmark used for search the item before the result.</summary>
    [JsonProperty("page_before")]
    public string? PageBefore { get; set; }
}
