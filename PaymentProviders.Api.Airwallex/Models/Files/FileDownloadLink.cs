using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FileDownloadLink
{
    /// <summary>Content type.</summary>
    [JsonProperty("content_type")]
    public string? ContentType { get; set; }

    /// <summary>File download URL expiration date.</summary>
    [JsonProperty("download_link_valid_until")]
    public string? DownloadLinkValidUntil { get; set; }

    /// <summary>File unique identifier.</summary>
    [JsonProperty("file_id")]
    public string? FileId { get; set; }

    /// <summary>File name, if provided during upload.</summary>
    [JsonProperty("filename")]
    public string? Filename { get; set; }

    /// <summary>File size in bytes.</summary>
    [JsonProperty("size")]
    public long? Size { get; set; }

    /// <summary>File download URL.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
