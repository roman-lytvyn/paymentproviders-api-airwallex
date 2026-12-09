using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PSPSettlementSplitsPspSettlementIntentRequest
{
    /// <summary>Unique request identifier. Max length 50 characters.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>A (partial) list of PSP Settlement Splits that comprise the PSP Settlement Intent. Maximum 2000 PSP Settlement Splits per call to this endpoint.</summary>
    [JsonProperty("splits")]
    public List<PSPSettlementSplitsPspSettlementIntentRequestSplitsItem>? Splits { get; set; }
}
