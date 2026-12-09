using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FundsSplitReversalsCreateRequest
{
    /// <summary>Amount of this reversal. You can only reverse up to the unreversed amount remaining of the Funds Split. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Unique identifier of Funds Split on which the Funds Split Reversal is created.</summary>
    [JsonProperty("funds_split_id")]
    public string? FundsSplitId { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Funds Split Reversal. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
