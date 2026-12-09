using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>File id of the photo file, only required if facial liveness check failed.</summary>
public class SimulationPhotoFileRequirement
{
    /// <summary>Error code for what caused this requirement.</summary>
    /// <seealso cref="SimulationPhotoFileRequirementErrorCode"/>
    [JsonProperty("error_code")]
    public string? ErrorCode { get; set; }

    /// <summary>Information on requirement for Photo File.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>Photo file as provided in the response from the File Service API.</summary>
    [JsonProperty("photo_file_id")]
    public string? PhotoFileId { get; set; }
}
