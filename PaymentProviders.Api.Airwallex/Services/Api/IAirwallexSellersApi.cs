using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSellersApi
{
    [Post("/api/v1/sellers/create")]
    Task<ApiResponse<SubsellerStatus>> Create([Body] SellersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/sellers/{id}/deactivate")]
    Task<ApiResponse<SubsellerStatus>> Deactivate(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/sellers/{id}")]
    Task<ApiResponse<SubsellerDetailsResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
