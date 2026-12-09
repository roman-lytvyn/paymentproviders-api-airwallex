using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexIssuingConfigApi
{
    [Get("/api/v1/issuing/config")]
    Task<ApiResponse<NonPciIssuingSetting>> List([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/issuing/config/update")]
    Task<ApiResponse<NonPciIssuingSetting>> Update([Body] IssuingConfigUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
