using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedPaymentAcceptanceEscalateDisputeRequest
{
    /// <summary>The adjusted amount of dispute.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The text description of why the dispute is escalated.</summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>The documents explain why the dispute is escalated. The list of File unique identifiers submitted via File Service.</summary>
    [JsonProperty("documents")]
    public List<string>? Documents { get; set; }

    /// <summary>The new due date of the dispute.</summary>
    [JsonProperty("due_at")]
    public string? DueAt { get; set; }
}
