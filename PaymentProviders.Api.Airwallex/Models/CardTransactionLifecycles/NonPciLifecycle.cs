using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciLifecycle
{
    /// <summary>Aggregated billing totals grouped by currency. Each entry contains cumulative amounts across all card transactions and transaction events within this lifecycle, including totals for authorized, debited, credited, declined, expired, pending, and reversed amounts.</summary>
    [JsonProperty("billing_amounts")]
    public List<NonPciAggregatedAmounts>? BillingAmounts { get; set; }

    /// <summary>Unique identifier of the card associated with this lifecycle.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Date and time when the lifecycle was created, in ISO 8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier of the lifecycle.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Date and time when the lifecycle was last updated (e.g., when a new card transaction or transaction event was added), in ISO 8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
