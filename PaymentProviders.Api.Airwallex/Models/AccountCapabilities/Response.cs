using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Response
{
    /// <summary>Additional details about the status of this capability.</summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>Details of this capability.</summary>
    [JsonProperty("details")]
    public Details? Details { get; set; }

    /// <summary>The type of entity of your declarant, one of <c>INDIVIDUAL</c>, <c>BUSINESS</c>.</summary>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>A unique identifier of the requested capability.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The status of this capability, one of <c>ENABLED</c>, <c>DISABLED</c>, <c>PENDING</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Last time this capability has been updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
