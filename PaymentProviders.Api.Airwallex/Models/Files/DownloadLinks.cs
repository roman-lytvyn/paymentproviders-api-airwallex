using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class DownloadLinks
{
    /// <summary>File unique identifiers that could not be found.</summary>
    [JsonProperty("absent_files")]
    public List<string>? AbsentFiles { get; set; }

    /// <summary>File download links.</summary>
    [JsonProperty("files")]
    public List<FileDownloadLink>? Files { get; set; }
}
