using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentAcceptanceConfigListMethodTypesResponse
{
    /// <summary>A flag which identifies whether there are more results.</summary>
    [JsonProperty("has_more")]
    public bool? HasMore { get; set; }

    /// <summary>List items.</summary>
    [JsonProperty("items")]
    public List<PaymentMethodTypeConfig>? Items { get; set; }
}
