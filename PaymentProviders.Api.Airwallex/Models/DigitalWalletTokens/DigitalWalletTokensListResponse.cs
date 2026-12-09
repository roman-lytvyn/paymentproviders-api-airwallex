using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class DigitalWalletTokensListResponse
{
    [JsonProperty("has_more")]
    public bool? HasMore { get; set; }

    [JsonProperty("items")]
    public List<NonPciDigitalWalletToken>? Items { get; set; }
}
