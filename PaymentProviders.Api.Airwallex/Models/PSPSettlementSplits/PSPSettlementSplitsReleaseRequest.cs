using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PSPSettlementSplitsReleaseRequest
{
    /// <summary>Unique request identifier. 1-50 characters long.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
