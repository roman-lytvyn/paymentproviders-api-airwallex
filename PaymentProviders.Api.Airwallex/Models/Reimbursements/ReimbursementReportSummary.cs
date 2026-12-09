using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Condensed view of a reimbursement report containing essential information without detailed line items. Used in list views, dashboards, and scenarios where detailed reimbursement data is not required.</summary>
public class ReimbursementReportSummary
{
    /// <summary>Unique identifier of the reimbursement report.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique identifier of the legal entity associated with this reimbursement report. Used for accounting segregation and compliance reporting across different legal entities.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>User-defined name for the reimbursement report.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Current status of the reimbursement report. Additional values may appear; implementations should handle unknown values gracefully.</summary>
    /// <seealso cref="ReimbursementReportSummaryStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Sync status for an accounting system.</summary>
    /// <seealso cref="SyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>Currency in which the reimbursement is paid to the beneficiary, as an ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("billing_currency")]
    public string? BillingCurrency { get; set; }

    /// <summary>Email addresses of users authorized to approve this reimbursement report. Defines the approval workflow and who can authorize payment processing.</summary>
    [JsonProperty("approvers")]
    public List<string>? Approvers { get; set; }

    /// <summary>Email address of the user who submitted this reimbursement report.</summary>
    [JsonProperty("created_by")]
    public string? CreatedBy { get; set; }

    /// <summary>Timestamp for when the resource was created in ISO8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Timestamp for when the resource was updated in ISO8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Unique identifier of the person who will receive the reimbursement payment.</summary>
    [JsonProperty("beneficiary_id")]
    public string? BeneficiaryId { get; set; }

    /// <summary>List of comments on reimbursement report.</summary>
    [JsonProperty("comments")]
    public List<Comment>? Comments { get; set; }

    /// <summary>Set of unique identifiers of reimbursement report transfers associated with this report. Contains all transfers that have a valid bank transfer unique identifier and are associated with this report. Empty set when no qualifying transfers exist.</summary>
    [JsonProperty("reimbursement_report_transfer_ids")]
    public List<string>? ReimbursementReportTransferIds { get; set; }
}
