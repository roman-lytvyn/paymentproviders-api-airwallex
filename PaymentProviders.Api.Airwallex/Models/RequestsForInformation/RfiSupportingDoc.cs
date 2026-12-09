using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class RfiSupportingDoc
{
    /// <summary>File id used in File Service API to get file download link.</summary>
    [JsonProperty("file_id")]
    public string? FileId { get; set; }
}
