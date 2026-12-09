using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataAccommodationsItemRatingsItem
{
    /// <summary>The score of this rating.</summary>
    [JsonProperty("score")]
    public string? Score { get; set; }

    /// <summary>The source of this rating.</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>The type of this rating. For example <c>Internal</c>, <c>External</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
