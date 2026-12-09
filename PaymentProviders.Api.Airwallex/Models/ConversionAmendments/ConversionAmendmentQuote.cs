using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ConversionAmendmentQuote
{
    /// <summary>Represents the indicative financial adjustment resulting from the amendment.</summary>
    [JsonProperty("charges")]
    public List<AmendmentCharge>? Charges { get; set; }

    /// <summary>Airwallex echoes the unique identifier of the conversion being amended.</summary>
    [JsonProperty("conversion_id")]
    public string? ConversionId { get; set; }

    /// <summary>Airwallex echoes any client-supplied metadata.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Airwallex echoes the request’s idempotency key.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Shortened transaction unique identifier for ease of use within Web GUI and with Airwallex support.</summary>
    [JsonProperty("short_reference_id")]
    public string? ShortReferenceId { get; set; }

    /// <summary>Defines the type of amendment to be created. Only <c>CANCEL</c> is supported.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
