using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Merchant of the card transaction.</summary>
public class SimulationMerchant
{
    /// <summary>Merchant category code.</summary>
    [JsonProperty("category_code")]
    public string? CategoryCode { get; set; }

    /// <summary>Merchant city.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Merchant country.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Merchant Name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
