using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SupportedCurrencies
{
    /// <summary>Supported currencies for conversion.</summary>
    [JsonProperty("conversion")]
    public ConvertableCurrencies? Conversion { get; set; }
}
