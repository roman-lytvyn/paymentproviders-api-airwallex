using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Represents a financial transfer generated for reimbursement report's payment processing. Contains details about the payment method, funding source, and synchronization status with external systems.</summary>
public class ReimbursementReportTransfer
{
    /// <summary>Unique identifier of the reimbursement report transfer.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Sync status for an accounting system.</summary>
    /// <seealso cref="SyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>Unique identifier of the Airwallex account that funds this reimbursement report transfer. This determines which account the transfer amount is debited from.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>Unique identifier of the person receiving funds from this reimbursement transfer.</summary>
    [JsonProperty("beneficiary_id")]
    public string? BeneficiaryId { get; set; }

    /// <summary>Unique identifier of the transfer used for this reimbursement report transfer.</summary>
    [JsonProperty("transfer_id")]
    public string? TransferId { get; set; }
}
