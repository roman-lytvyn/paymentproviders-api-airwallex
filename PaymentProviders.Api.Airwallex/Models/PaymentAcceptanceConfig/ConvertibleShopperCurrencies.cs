using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ConvertibleShopperCurrencies
{
    /// <summary>A list of shopper currencies available for currency conversion. Each currency is represented by a 3-letter ISO-4217 code.</summary>
    [JsonProperty("items")]
    public List<string>? Items { get; set; }
}
