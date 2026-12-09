using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class FilesService
{
    private readonly AirwallexTransport _transport;

    internal FilesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all File Download Links. Populate the download request with a list of file unique identifiers and the API responds with associated download links. Links will be valid for 1 day. Files do not exceed 20MB. Can also be used by Scale platforms to download files for connected accounts using the x-on-behalf-of header.</summary>
    public Task<AirwallexResponse<DownloadLinks>> DownloadLinksAsync(FilesDownloadLinksRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FilesApi.DownloadLinks(request, _transport.Headers(requestOptions), cancellationToken));
}
