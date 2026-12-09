using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional details populated after the transaction is sent to Airwallex's downstream for processing. Only available for some transfer methods - see Product Docs for details.</summary>
public class SimulationDispatchInfo
{
    /// <summary>A reference unique identifier to track a transfer after it's dispatched from Airwallex.</summary>
    [JsonProperty("external_reference")]
    public string? ExternalReference { get; set; }

    /// <summary>The definition of the <c>external_reference</c> in the payment system.</summary>
    [JsonProperty("external_reference_type")]
    public string? ExternalReferenceType { get; set; }
}
