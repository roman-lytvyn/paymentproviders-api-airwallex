using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BatchTransferItem
{
    /// <summary>Any detailed error codes if status is <c>VALIDATION_FAILED</c> or <c>BOOKING_FAILED</c>.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetails>? Errors { get; set; }

    /// <summary>System generated batch transfer item id, can be used to delete batch items.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Original request_id of the user for the batch item.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Batch transfer item statuses, can be one of: <c>VALIDATION_FAILED</c>, <c>VALIDATED</c>, <c>BOOKING</c>, <c>BOOKED</c>, <c>BOOKING_FAILED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Transfer draft preview after obtaining a quote. It will no longer be available once batch transfer is booked.</summary>
    [JsonProperty("transfer_draft")]
    public TransferDraft? TransferDraft { get; set; }

    /// <summary>System generated transaction id of the batch item, if not booked, return null.</summary>
    [JsonProperty("transfer_id")]
    public string? TransferId { get; set; }

    /// <summary>The time this batch transfer was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
