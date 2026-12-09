using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexLinkedAccountsApi
{
    [Post("/api/v1/linked_accounts/auth")]
    Task<ApiResponse<LinkedAccountAuth>> Auth([Body] LinkedAccountsAuthRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/linked_accounts/{id}/complete_auth")]
    Task<ApiResponse<bool>> CompleteAuth(string id, [Body] LinkedAccountsCompleteAuthRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/linked_accounts/{id}/confirm")]
    Task<ApiResponse<Dictionary<string, dynamic>>> Confirm(string id, [Body] LinkedAccountsConfirmRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/linked_accounts/create")]
    Task<ApiResponse<LinkedAccount>> Create([Body] LinkedAccountsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/linked_accounts")]
    Task<ApiResponse<LinkedAccountsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/linked_accounts/{id}/balances")]
    Task<ApiResponse<LinkedAccountsListBalancesResponse>> ListBalances(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/linked_accounts/{id}/auth")]
    Task<ApiResponse<LinkedAccountAuth>> Refresh(string id, [Body] LinkedAccountsRefreshRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/linked_accounts/{id}")]
    Task<ApiResponse<LinkedAccount>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/linked_accounts/{id}/mandate")]
    Task<ApiResponse<CoreResourcesMandate>> GetMandate(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/linked_accounts/{id}/mandate")]
    Task<ApiResponse<CoreResourcesMandate>> UpdateMandate(string id, [Body] LinkedAccountsUpdateMandateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/linked_accounts/{id}/suspend")]
    Task<ApiResponse<bool>> Suspend(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/linked_accounts/{id}/verify_microdeposits")]
    Task<ApiResponse<LinkedAccount>> VerifyMicrodeposits(string id, [Body] LinkedAccountsVerifyMicrodepositsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
