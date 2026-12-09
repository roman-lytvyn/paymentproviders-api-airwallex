using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ApplePayRegisteredDomains
{
    /// <summary>All registered domains.</summary>
    [JsonProperty("items")]
    public List<string>? Items { get; set; }
}
