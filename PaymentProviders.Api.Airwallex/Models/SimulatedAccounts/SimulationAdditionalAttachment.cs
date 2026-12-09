using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationAdditionalAttachment
{
    /// <summary>Optional field for any additional notes or text description for the file.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Unique identifier of file as provided in the response from the File Service API.</summary>
    [JsonProperty("file_id")]
    public string? FileId { get; set; }

    /// <summary>Tag of the additional file.</summary>
    /// <seealso cref="SimulationAdditionalAttachmentTag"/>
    [JsonProperty("tag")]
    public string? Tag { get; set; }
}
