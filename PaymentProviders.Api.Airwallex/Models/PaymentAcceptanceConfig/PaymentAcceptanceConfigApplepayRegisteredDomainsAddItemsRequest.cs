using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentAcceptanceConfigApplepayRegisteredDomainsAddItemsRequest
{
    /// <summary>A list of domains to be registered.</summary>
    [JsonProperty("items")]
    public List<string>? Items { get; set; }
}
