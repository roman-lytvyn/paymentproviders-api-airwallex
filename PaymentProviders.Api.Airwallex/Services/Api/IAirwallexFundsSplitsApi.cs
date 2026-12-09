using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexFundsSplitsApi
{
    [Post("/api/v1/pa/funds_splits/create")]
    Task<ApiResponse<FundSplit>> Create([Body] FundsSplitsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/funds_splits")]
    Task<ApiResponse<FundsSplitsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/funds_splits/{id}/release")]
    Task<ApiResponse<FundSplit>> Release(string id, [Body] FundsSplitsReleaseRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/funds_splits/{id}")]
    Task<ApiResponse<FundSplit>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
