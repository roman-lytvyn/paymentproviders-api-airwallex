using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The amount of associated PSP settlement deposits does not match the amount of the PSP settlement intent.</summary>
public class MatchingPspSettlementRequired
{
    /// <summary>Information about this requirement.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
