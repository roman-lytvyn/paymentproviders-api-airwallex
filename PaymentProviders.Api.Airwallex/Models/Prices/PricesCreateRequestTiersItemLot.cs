using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Defines how quantity is grouped into billable lots. The unit_amount is then applied per lot. If not set, quantity is treated as the number of billable lots. Only applicable for <c>VOLUME</c> and <c>GRADUATED</c> prices.</summary>
public class PricesCreateRequestTiersItemLot
{
    /// <summary>Specifies how to round the calculated lots when the total quantity is not an exact multiple of the size. One of <c>UP</c>.</summary>
    [JsonProperty("rounding_mode")]
    public string? RoundingMode { get; set; }

    /// <summary>The amount of quantity that constitutes a single billable lot.</summary>
    [JsonProperty("size")]
    public long? Size { get; set; }
}
