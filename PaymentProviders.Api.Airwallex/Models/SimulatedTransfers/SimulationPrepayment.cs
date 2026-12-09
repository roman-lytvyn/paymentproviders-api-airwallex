using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Prepayment details for a schedule transfer with currency conversions at a confirmed rate.</summary>
public class SimulationPrepayment
{
    /// <summary>The prepayment amount to be paid.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The prepayment currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
