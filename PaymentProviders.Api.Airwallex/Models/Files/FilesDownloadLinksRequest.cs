using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FilesDownloadLinksRequest
{
    /// <summary>List of file unique identifiers to retrieve download links for.</summary>
    [JsonProperty("file_ids")]
    public List<string>? FileIds { get; set; }
}
