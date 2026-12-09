using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Supplementary Materials.</summary>
public class SimulationSupplementaryMaterials
{
    /// <summary>Additional files.</summary>
    [JsonProperty("additional_files")]
    public List<SimulationAdditionalAttachment>? AdditionalFiles { get; set; }
}
