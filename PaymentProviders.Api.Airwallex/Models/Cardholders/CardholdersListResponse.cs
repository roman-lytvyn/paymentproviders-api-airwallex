using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CardholdersListResponse
{
    [JsonProperty("has_more")]
    public bool? HasMore { get; set; }

    [JsonProperty("items")]
    public List<NonPciCardholder>? Items { get; set; }
}
