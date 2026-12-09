using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BatchTransfer
{
    /// <summary>The funding information of this batch transfer.</summary>
    [JsonProperty("funding")]
    public BatchFunding? Funding { get; set; }

    /// <summary>System generated batch transfer id.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of key-value pairs for storing your own data together with the batch transfer.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The name of the batch transfer.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Summary of all transfer quotes in the batch. Quotes are consolidated based on currency pairs.</summary>
    [JsonProperty("quote_summary")]
    public QuoteSummary? QuoteSummary { get; set; }

    /// <summary>Additional information about this batch transfer, which will not be passed to the beneficiary.</summary>
    [JsonProperty("remarks")]
    public string? Remarks { get; set; }

    /// <summary>A unique batch transfer reference specified by the client.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>System generated batch short reference id.</summary>
    [JsonProperty("short_reference_id")]
    public string? ShortReferenceId { get; set; }

    /// <summary>Batch transfer statuses, can be one of: <c>DRAFTING</c>, <c>IN_APPROVAL</c>, <c>APPROVAL_RECALLED</c>, <c>APPROVAL_REJECTED</c>, <c>APPROVAL_BLOCKED</c>, <c>SCHEDULED</c>, <c>OVERDUE</c>, <c>BOOKING</c>, <c>PARTIALLY_BOOKED</c>, <c>BOOKED</c>, <c>FAILED</c>, <c>CANCELLATION_REQUESTED</c>, <c>CANCELLED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The total count of items within the batch transfer.</summary>
    [JsonProperty("total_item_count")]
    public long? TotalItemCount { get; set; }

    /// <summary>Date when batch transfer is scheduled to be processed.</summary>
    [JsonProperty("transfer_date")]
    public string? TransferDate { get; set; }

    /// <summary>The time this batch transfer was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The total count of valid batch transfer items contained. Invalid items will also be stored in the batch, you can use add_items and delete_items API to update it or execute without those invalid items.</summary>
    [JsonProperty("valid_item_count")]
    public long? ValidItemCount { get; set; }
}
