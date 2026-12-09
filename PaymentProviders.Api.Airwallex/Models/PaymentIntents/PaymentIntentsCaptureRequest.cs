using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCaptureRequest
{
    /// <summary>Amount to capture. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>When provided, it creates specified funds splits that are automatically released after the Payment Intent succeeds.</summary>
    [JsonProperty("funds_split_data")]
    public List<PaymentIntentsCaptureRequestFundsSplitDataItem>? FundsSplitData { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
