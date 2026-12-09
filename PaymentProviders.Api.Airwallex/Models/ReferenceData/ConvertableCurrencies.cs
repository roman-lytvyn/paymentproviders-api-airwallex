using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Supported currencies for conversion.</summary>
public class ConvertableCurrencies
{
    /// <summary>List of buyable currencies.</summary>
    [JsonProperty("buy_currencies")]
    public List<string>? BuyCurrencies { get; set; }

    /// <summary>List of sellable currencies.</summary>
    [JsonProperty("sell_currencies")]
    public List<string>? SellCurrencies { get; set; }
}
