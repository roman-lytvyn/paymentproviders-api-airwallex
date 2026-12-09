using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class WebhooksCreateRequest
{
    /// <summary>The endpoint where events are sent to.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>The API version which controls the event payload structure. It should be in YYYY-MM-DD format, e.g. <c>2022-11-11</c>.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }

    /// <summary>A list of events subscribed by this webhook. Events cannot be modified after creation. Only events matching your API key scopes are allowed.</summary>
    [JsonProperty("events")]
    public List<string>? Events { get; set; }

    /// <summary>A unique request identifier specified by the client for idempotency. Up to 50 characters.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
