using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexOffboardingsApi
{
    [Post("/api/v1/accounts/{accountId}/offboardings/create")]
    Task<ApiResponse<EmbeddedFinanceOffboarding>> Create(string accountId, [Body] OffboardingsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounts/{accountId}/offboardings")]
    Task<ApiResponse<OffboardingsListResponse>> List(string accountId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounts/{accountId}/offboardings/{id}")]
    Task<ApiResponse<EmbeddedFinanceOffboarding>> Get(string accountId, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
