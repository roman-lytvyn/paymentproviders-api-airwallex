using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedPaymentAcceptanceCreateDisputeRequest
{
    /// <summary>The amount of dispute in transaction currency. The original payment amount is used by default.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The text description of why the dispute is raised.</summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>The documents explain why the dispute is raised. The list of File unique identifiers submitted via File Service.</summary>
    [JsonProperty("documents")]
    public List<string>? Documents { get; set; }

    /// <summary>The due date of dispute.</summary>
    [JsonProperty("due_at")]
    public string? DueAt { get; set; }

    /// <summary>The unique identifier of PaymentIntent to raise a dispute against.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }

    /// <summary>The reason code for the dispute. Must be a valid reason code for the given processor.</summary>
    [JsonProperty("reason_code")]
    public string? ReasonCode { get; set; }

    /// <summary>The stage of dispute.</summary>
    [JsonProperty("stage")]
    public string? Stage { get; set; }
}
