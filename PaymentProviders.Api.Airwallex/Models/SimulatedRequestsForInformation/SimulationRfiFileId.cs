using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationRfiFileId
{
    /// <summary>File id provided in the response from the File Service API.</summary>
    [JsonProperty("file_id")]
    public string? FileId { get; set; }
}
