using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Awaiting a PSP settlement intent.</summary>
public class PspSettlementIntentRequired
{
    /// <summary>Information about this requirement.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
