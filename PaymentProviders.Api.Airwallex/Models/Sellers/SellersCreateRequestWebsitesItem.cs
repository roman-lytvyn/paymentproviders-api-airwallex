using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SellersCreateRequestWebsitesItem
{
    /// <summary>Website URL.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
