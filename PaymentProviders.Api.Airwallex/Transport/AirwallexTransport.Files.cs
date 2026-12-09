using System.Net.Http.Headers;
using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.Transport;

internal sealed partial class AirwallexTransport
{
	/// <summary>Sends a file with the form fields that describe it to the files address.</summary>
	public Task<AirwallexResponse<FileInformation>> UploadAsync(AirwallexFile file, string? notes, string? purpose,
		AirwallexRequestOptions? requestOptions, CancellationToken cancellationToken)
	{
		var form = new MultipartFormDataContent();
		var part = new StreamContent(file.Content);
		part.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType ?? MediaType(file.FileName));
		form.Add(part, "file", file.FileName);
		if (!string.IsNullOrEmpty(notes))
			form.Add(new StringContent(notes!), "notes");
		if (!string.IsNullOrEmpty(purpose))
			form.Add(new StringContent(purpose!), "purpose");

		return SendRequestAsync<FileInformation>("files", new HttpRequestMessage(HttpMethod.Post, "api/v1/files/upload") { Content = form }, requestOptions, cancellationToken);
	}

	private static string MediaType(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
	{
		".jpg" or ".jpeg" => "image/jpeg",
		".png" => "image/png",
		".pdf" => "application/pdf",
		_ => "application/octet-stream"
	};
}
