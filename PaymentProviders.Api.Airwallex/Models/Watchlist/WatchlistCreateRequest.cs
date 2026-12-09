using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class WatchlistCreateRequest
{
    /// <summary>Risk action to be taken by the risk engine: Use <c>BLOCK</c>, <c>VERIFY</c>, <c>ACCEPT</c> to always perform the associated risk action. The risk engine will prioritize actions in the following order: <c>BLOCK</c>&gt;<c>VERIFY</c>&gt;<c>ACCEPT</c>. Please note that <c>ACCEPT</c> functionality will only be available to users with good fraud performance and will be subject to reasonable usage limits.</summary>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>The reason for adding this item to the Watchlist.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Unique id for the request.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The status of the list item should be one of:<c>ACTIVE</c>,<c>INACTIVE</c>. Default is:<c>ACTIVE</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The type of the Watchlist item: <c>CARD_BIN</c>, <c>CARD_FINGERPRINT</c>, <c>CARD_ISSUER_COUNTRY_CODE</c>, <c>CUSTOMER_EMAIL</c>, <c>CUSTOMER_ID</c>. Please note that <c>ACCEPT</c> Watchlist only supports <c>CARD_FINGERPRINT</c>, <c>CUSTOMER_EMAIL</c> and <c>CUSTOMER_ID</c>. The following data fields are case sensitive: <c>CARD_FINGERPRINT</c>, <c>CUSTOMER_ID</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The value of the item corresponding to the correct type.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
