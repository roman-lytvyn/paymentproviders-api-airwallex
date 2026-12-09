using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>PSP settlement deposit reference corresponds to multiple PSP settlement intents. Please specify in the PSP settlement intents which PSP settlement deposits correspond to them.</summary>
public class ReferenceDisambiguationRequired
{
    [JsonProperty("message")]
    public string? Message { get; set; }
}
