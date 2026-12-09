using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexDirectDebitsApi
{
    [Post("/api/v1/direct_debits/{transactionId}/cancel")]
    Task<ApiResponse<bool>> Cancel(string transactionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/direct_debits")]
    Task<ApiResponse<DirectDebitsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/direct_debits/{transactionId}")]
    Task<ApiResponse<DirectDebit>> Get(string transactionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
