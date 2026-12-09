using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentAcceptanceConfigApplepayRegisteredDomainsRemoveItemsRequest
{
    /// <summary>A list of domains to be removed.</summary>
    [JsonProperty("items")]
    public List<string>? Items { get; set; }

    /// <summary>The reason for removing these domains. Maximum length is 500.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
