using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The funding information of this payment.</summary>
public class SimulationFunding
{
    /// <summary>Can be one of: <c>FASTER_DIRECT_DEBIT</c>, <c>DIRECT_DEBIT</c>.</summary>
    [JsonProperty("deposit_type")]
    public string? DepositType { get; set; }

    /// <summary>Details about why the funding has failed. Only present when the funding is in a failure state.</summary>
    [JsonProperty("failure_details")]
    public SimulationFailureDetails? FailureDetails { get; set; }

    /// <summary>Empty unless the funding is in an error state.</summary>
    [JsonProperty("failure_reason")]
    public string? FailureReason { get; set; }

    /// <summary>The id of the funding source, it can be null if using a wallet.</summary>
    [JsonProperty("funding_source_id")]
    public string? FundingSourceId { get; set; }

    /// <summary>The funding status of this payment. Please see details in Funding Statuses.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
