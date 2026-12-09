using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationPhotoHoldingIdRequired
{
    /// <summary>Error code for what caused this requirement.</summary>
    [JsonProperty("error_code")]
    public string? ErrorCode { get; set; }

    /// <summary>File id of identification file.</summary>
    [JsonProperty("front_file_id")]
    public string? FrontFileId { get; set; }

    /// <summary>Information on requirement for photo of person holding their id.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>Photo file as provided in the response from the File Service API.</summary>
    [JsonProperty("photo_file_id")]
    public string? PhotoFileId { get; set; }
}
