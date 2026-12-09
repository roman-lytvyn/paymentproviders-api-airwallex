using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SubsellerStatus
{
    /// <summary>Creation timestamp in ISO8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier of the seller.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Status of the seller.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Last update timestamp in ISO8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
