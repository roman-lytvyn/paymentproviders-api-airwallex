using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexFilesApi
{
    [Post("/api/v1/files/download_links")]
    Task<ApiResponse<DownloadLinks>> DownloadLinks([Body] FilesDownloadLinksRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
