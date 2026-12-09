using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>File attachment containing supporting documentation such as receipts, invoices, or other proof of expense. Used for compliance, audit trails, and approval workflows.</summary>
public class Attachment
{
    /// <summary>Unique identifier of the attachment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>MIME type of the attached file. Common types include <c>image/jpeg</c>, <c>image/png</c>, and <c>application/pdf</c>.</summary>
    [JsonProperty("content_type")]
    public string? ContentType { get; set; }

    /// <summary>Original filename of the uploaded attachment, including the file extension.</summary>
    [JsonProperty("file_name")]
    public string? FileName { get; set; }

    /// <summary>URL to access and download the attachment file.</summary>
    [JsonProperty("file_url")]
    public string? FileUrl { get; set; }

    /// <summary>Timestamp for when the resource was created in ISO8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
