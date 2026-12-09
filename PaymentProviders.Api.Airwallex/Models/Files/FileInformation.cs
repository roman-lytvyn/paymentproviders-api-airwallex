using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>A file stored by Airwallex.</summary>
public class FileInformation
{
	/// <summary>The id of the file.</summary>
	[JsonProperty("file_id")]
	public string? FileId { get; set; }

	/// <summary>The name of the file.</summary>
	[JsonProperty("filename")]
	public string? Filename { get; set; }

	/// <summary>The notes sent with the file.</summary>
	[JsonProperty("notes")]
	public string? Notes { get; set; }

	/// <summary>The type of the object.</summary>
	[JsonProperty("object_type")]
	public string? ObjectType { get; set; }

	/// <summary>The size of the file in bytes.</summary>
	[JsonProperty("size")]
	public long? Size { get; set; }

	/// <summary>When the file was created, as a Unix time.</summary>
	[JsonProperty("created")]
	public long? Created { get; set; }
}
