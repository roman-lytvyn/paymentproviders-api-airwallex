using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvalidConversionDates
{
    /// <summary>Currency pair that the invalid conversion dates are applicable to.</summary>
    [JsonProperty("currency_pair")]
    public string? CurrencyPair { get; set; }

    /// <summary>List of invalid conversion dates.</summary>
    [JsonProperty("invalid_conversion_dates")]
    public List<InvalidConversionDate>? InvalidConversionDatesValue { get; set; }
}
