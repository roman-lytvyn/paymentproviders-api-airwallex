using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class WatchlistUpdateRequest
{
    /// <summary>The reason for adding this item to the Watchlist.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Unique id for the request.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The status of the list item should be one of:<c>ACTIVE</c>,<c>INACTIVE</c>. Default is:<c>ACTIVE</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The value of the item corresponding to the correct type.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
