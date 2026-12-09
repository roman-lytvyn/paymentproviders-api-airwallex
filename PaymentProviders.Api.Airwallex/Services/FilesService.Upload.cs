using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class FilesService
{
	/// <summary>Uploads a file, sent to the files address of the environment. The answer holds its <c>file_id</c>.</summary>
	/// <param name="file">The file to upload; the name is at most 50 characters.</param>
	/// <param name="notes">Notes about the file; at most 50 characters.</param>
	/// <param name="purpose">The intended use of the file; general-purpose when not set.</param>
	public Task<AirwallexResponse<FileInformation>> UploadAsync(AirwallexFile file, string? notes = null, string? purpose = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.UploadAsync(file ?? throw new System.ArgumentNullException(nameof(file)), notes, purpose, requestOptions, cancellationToken);
}
