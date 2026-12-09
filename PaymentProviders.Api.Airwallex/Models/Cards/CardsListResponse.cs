using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CardsListResponse
{
    [JsonProperty("has_more")]
    public bool? HasMore { get; set; }

    [JsonProperty("items")]
    public List<NonPciCardSummary>? Items { get; set; }
}
