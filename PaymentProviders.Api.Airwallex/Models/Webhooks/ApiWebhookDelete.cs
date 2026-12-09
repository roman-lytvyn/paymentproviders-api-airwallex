using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Response confirming webhook deletion.</summary>
public class ApiWebhookDelete
{
    /// <summary>Unique identifier of the Webhook object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether the webhook was successfully deleted.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }
}
