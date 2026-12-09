using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The current RFI request you are required to respond to.</summary>
public class SimulationRfiRequest
{
    /// <summary>Timestamp the RFI request was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Timestamp the RFI request will expire, and the RFI status will be transited to <c>CLOSED</c>.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>List of questions.</summary>
    [JsonProperty("questions")]
    public List<SimulationRfiRequestItem>? Questions { get; set; }

    /// <summary>The latest timestamp the RFI request was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
