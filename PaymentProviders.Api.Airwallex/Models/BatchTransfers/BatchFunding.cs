using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The funding information of this batch transfer.</summary>
public class BatchFunding
{
    /// <summary>Can be one of: <c>FASTER_DIRECT_DEBIT</c>, <c>DIRECT_DEBIT</c>.</summary>
    [JsonProperty("deposit_type")]
    public string? DepositType { get; set; }

    /// <summary>Details about why the funding has failed. Only present when the funding is in a failure state.</summary>
    [JsonProperty("failure_details")]
    public PayoutsFailureDetails? FailureDetails { get; set; }

    /// <summary>The id of the funding source, it can be null if using a wallet.</summary>
    [JsonProperty("funding_source_id")]
    public string? FundingSourceId { get; set; }

    /// <summary>A user specified reference that will be displayed to the Direct Debit bank account owner on the bank statement.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The Funding statuses of this batch transfer, can be one of <c>SCHEDULED</c>, <c>PROCESSING</c>, <c>FUNDED</c>, <c>FAILED</c>, <c>REVERSED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
