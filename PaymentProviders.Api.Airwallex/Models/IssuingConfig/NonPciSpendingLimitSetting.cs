using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciSpendingLimitSetting
{
    /// <summary>Currency code of the card spending limit setting.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Default card spending limit amount of no limit set when create/update card.</summary>
    [JsonProperty("default")]
    public decimal? Default { get; set; }

    /// <summary>Maximum spending limit user can set for the card. When create/update card, if spending limit exceed this amount, the create/update card request will be rejected.</summary>
    [JsonProperty("maximum")]
    public decimal? Maximum { get; set; }
}
