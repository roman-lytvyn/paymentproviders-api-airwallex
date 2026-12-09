namespace PaymentProviders.Api.Airwallex;

/// <summary>A file sent to Airwallex.</summary>
public class AirwallexFile
{
	public AirwallexFile(Stream content, string fileName, string? contentType = null)
	{
		Content = content ?? throw new ArgumentNullException(nameof(content));
		FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
		ContentType = contentType;
	}

	public Stream Content { get; }

	/// <summary>The name of the file; at most 50 characters.</summary>
	public string FileName { get; }

	/// <summary>Media type; guessed from the file extension when not set.</summary>
	public string? ContentType { get; }
}
