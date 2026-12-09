using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciTransactionDispute
{
    /// <summary>Additional information for the dispute.</summary>
    [JsonProperty("additional_info")]
    public NonPciAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Dispute amount.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The unique identifier for the disputed card transaction event.</summary>
    [JsonProperty("card_transaction_event_id")]
    public string? CardTransactionEventId { get; set; }

    /// <summary>Time when the dispute was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The detailed status of the dispute life cycle between Airwallex and the card scheme.</summary>
    /// <seealso cref="NonPciTransactionDisputeDetailedStatus"/>
    [JsonProperty("detailed_status")]
    public string? DetailedStatus { get; set; }

    /// <summary>The unique identifier for this dispute.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The latest notes that was added to the dispute.</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>The reason for raising the dispute. Learn more about the dispute reasons.</summary>
    /// <seealso cref="Reason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>A value added for your internal reference.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The latest status of the dispute. Learn more about the dispute statuses.</summary>
    /// <seealso cref="NonPciTransactionDisputeStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("update_history")]
    public List<NonPciDisputeMessage>? UpdateHistory { get; set; }

    /// <summary>Time when the dispute was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The party who updated the dispute.</summary>
    /// <seealso cref="UpdatedBy"/>
    [JsonProperty("updated_by")]
    public string? UpdatedBy { get; set; }
}
