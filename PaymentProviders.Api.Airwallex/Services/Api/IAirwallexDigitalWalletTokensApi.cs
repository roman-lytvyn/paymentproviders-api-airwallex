using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexDigitalWalletTokensApi
{
    [Post("/api/v1/issuing/digital_wallet_tokens/{id}/lifecycle")]
    Task<ApiResponse<string>> Lifecycle(string id, [Body] DigitalWalletTokensLifecycleRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/digital_wallet_tokens")]
    Task<ApiResponse<DigitalWalletTokensListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/digital_wallet_tokens/{id}")]
    Task<ApiResponse<NonPciDigitalWalletToken>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
