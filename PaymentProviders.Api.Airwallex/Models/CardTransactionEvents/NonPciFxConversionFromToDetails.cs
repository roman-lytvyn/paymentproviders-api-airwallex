using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Currency conversion details, present when the billing currency differs from the transaction currency.</summary>
public class NonPciFxConversionFromToDetails
{
    /// <summary>The source currency of the conversion (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("from_currency")]
    public string? FromCurrency { get; set; }

    /// <summary>The effective rate of fx after markup, in the from -&gt; to direction.</summary>
    [JsonProperty("rate")]
    public decimal? Rate { get; set; }

    /// <summary>The target currency of the conversion (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("to_currency")]
    public string? ToCurrency { get; set; }
}
