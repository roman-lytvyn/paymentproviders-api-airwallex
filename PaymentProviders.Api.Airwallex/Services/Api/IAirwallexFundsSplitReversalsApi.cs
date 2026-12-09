using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexFundsSplitReversalsApi
{
    [Post("/api/v1/pa/funds_split_reversals/create")]
    Task<ApiResponse<FundsSplitReversal>> Create([Body] FundsSplitReversalsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/funds_split_reversals")]
    Task<ApiResponse<FundsSplitReversalsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/funds_split_reversals/{id}")]
    Task<ApiResponse<FundsSplitReversal>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
