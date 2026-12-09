using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ListItem
{
    /// <summary>Risk action to be taken by the risk engine: Use <c>BLOCK</c>, <c>VERIFY</c>, <c>ACCEPT</c> to always perform the associated risk action. The risk engine will prioritize actions in the following order: <c>BLOCK</c>&gt;<c>VERIFY</c>&gt;<c>ACCEPT</c>. Please note that <c>ACCEPT</c> functionality will only be available to users with good fraud performance and will be subject to reasonable usage limits.</summary>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>The latest timestamp the Watchlist item was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier for the item.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The reason for adding this item to the Watchlist.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Unique request id for the item.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The status of the list item will be one of: <c>ACTIVE</c>, <c>INACTIVE</c>, <c>DEACTIVATED</c>. Default is <c>ACTIVE</c>. Some list items may be forcefully <c>DEACTIVATED</c> based on fraud performance.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The type of the Watchlist item.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The latest timestamp the Watchlist item was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The value of the item corresponding to the correct type.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
