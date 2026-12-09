using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexConnectedAccountTransfersApi
{
    [Post("/api/v1/connected_account_transfers/create")]
    Task<ApiResponse<ConnectedAccountTransfer>> Create([Body] ConnectedAccountTransfersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/connected_account_transfers")]
    Task<ApiResponse<ConnectedAccountTransfersListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/connected_account_transfers/{id}")]
    Task<ApiResponse<ConnectedAccountTransfer>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
