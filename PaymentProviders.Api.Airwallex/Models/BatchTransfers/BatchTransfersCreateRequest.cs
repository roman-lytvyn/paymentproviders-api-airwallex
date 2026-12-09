using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BatchTransfersCreateRequest
{
    /// <summary>Specify funding source for the batch. If not set, default is wallet.</summary>
    [JsonProperty("funding_source")]
    public BatchTransfersCreateRequestFundingSource? FundingSource { get; set; }

    /// <summary>A set of key-value pairs for storing your own data together with the batch transfer.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The name of the batch transfer.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Additional information about this batch transfer, which will not be passed to the beneficiary.</summary>
    [JsonProperty("remarks")]
    public string? Remarks { get; set; }

    /// <summary>A unique batch payout reference specified by the client. Batch payout create requests with the same request_id will be rejected.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>If you are using your Wallet as the funding source, you can specify a current or future date (ISO 8601 format) for when the batch transfer items should be processed. If left blank, the transfer date will default to the earliest possible date.</summary>
    [JsonProperty("transfer_date")]
    public string? TransferDate { get; set; }
}
