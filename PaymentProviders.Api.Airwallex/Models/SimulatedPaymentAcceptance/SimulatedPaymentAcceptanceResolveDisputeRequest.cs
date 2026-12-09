using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedPaymentAcceptanceResolveDisputeRequest
{
    /// <summary>The resolved amount. The full disputed amount is used by default.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The text explains why the dispute is resolved.</summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>The party who is in favor of when resolving the dispute.</summary>
    /// <seealso cref="SimulatedPaymentAcceptanceResolveDisputeRequestInFavorOf"/>
    [JsonProperty("in_favor_of")]
    public string? InFavorOf { get; set; }
}
