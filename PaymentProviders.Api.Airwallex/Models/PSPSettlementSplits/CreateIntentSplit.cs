using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreateIntentSplit
{
    /// <summary>PSP Settlement Intent unique identifier for which this PSP Settlement Split is a part. The value is returned by the API endpoint for creating or getting a PSP Settlement Intent.</summary>
    [JsonProperty("psp_settlement_intent_id")]
    public string? PspSettlementIntentId { get; set; }

    /// <summary>Unique request identifier. Max length 50 characters.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
