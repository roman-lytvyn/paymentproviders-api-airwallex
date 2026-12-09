using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPlatformReportsApi
{
    [Post("/api/v1/platform_reports/create")]
    Task<ApiResponse<CreateScaleReportRes>> Create([Body] PlatformReportsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/platform_reports/{id}")]
    Task<ApiResponse<GetScaleReportRes>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
