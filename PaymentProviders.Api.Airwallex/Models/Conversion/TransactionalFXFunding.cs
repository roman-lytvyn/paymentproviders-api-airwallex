using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The funding information for this conversion.</summary>
public class TransactionalFXFunding
{
    /// <seealso cref="TransactionalFXFundingDebitType"/>
    [JsonProperty("debit_type")]
    public string? DebitType { get; set; }

    /// <summary>Empty unless the funding is in an error state.</summary>
    [JsonProperty("failure_reason")]
    public string? FailureReason { get; set; }

    /// <summary>The id of the funding source, it can be null if using a wallet.</summary>
    [JsonProperty("funding_source_id")]
    public string? FundingSourceId { get; set; }

    /// <summary>The funding statuses of this conversion.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
