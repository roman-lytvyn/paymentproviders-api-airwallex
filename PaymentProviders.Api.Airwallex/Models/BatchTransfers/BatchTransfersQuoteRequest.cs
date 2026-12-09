using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BatchTransfersQuoteRequest
{
    /// <summary>Quote validity period.. The value will default to MIN_1 if not specified.</summary>
    /// <seealso cref="Validity"/>
    [JsonProperty("validity")]
    public string? Validity { get; set; }
}
