using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ApiWebhook
{
    /// <summary>The unique identifier of the Webhook object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The endpoint where events are sent to.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>The secret to verify that events are sent from Airwallex. See this guide for details.</summary>
    [JsonProperty("secret")]
    public string? Secret { get; set; }

    /// <summary>The API version which controls the event payload structure. It should be in YYYY-MM-DD format, e.g. <c>2022-11-11</c>.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }

    /// <summary>A list of events subscribed by this webhook. Events cannot be modified after creation. Only events matching your API key scopes are allowed.</summary>
    [JsonProperty("events")]
    public List<string>? Events { get; set; }

    /// <summary>The time when this webhook was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The time when this webhook was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>A unique request identifier specified by the client for idempotency. Up to 50 characters.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
