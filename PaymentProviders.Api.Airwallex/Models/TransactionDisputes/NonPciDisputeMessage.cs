using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciDisputeMessage
{
    /// <summary>The list of file id containing the evidence added to the dispute during the dispute process.</summary>
    [JsonProperty("evidence_files")]
    public List<string>? EvidenceFiles { get; set; }

    /// <summary>The note added to the dispute.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>Time when the dispute was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The party who updated the dispute.</summary>
    /// <seealso cref="UpdatedBy"/>
    [JsonProperty("updated_by")]
    public string? UpdatedBy { get; set; }
}
