using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Latest Payment Attempt that was created under the Payment Intent.</summary>
public class PaymentAttemptId
{
    /// <summary>Unique identifier for the Payment Attempt.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
