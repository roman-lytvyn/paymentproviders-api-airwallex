using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexAccountsApi
{
    [Post("/api/v1/accounts/{id}/terms_and_conditions/agree")]
    Task<ApiResponse<Account>> AgreeTermsAndConditions(string id, [Body] AccountsAgreeTermsAndConditionsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/accounts/create")]
    Task<ApiResponse<Account>> Create([Body] AccountsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/account/amendments/create")]
    Task<ApiResponse<EmbeddedFinanceAmendment>> CreateAmendment([Body] AccountsCreateAmendmentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/account")]
    Task<ApiResponse<Account>> Detail([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounts")]
    Task<ApiResponse<AccountsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/accounts/{id}/reactivate")]
    Task<ApiResponse<List<Account>>> Reactivate(string id, [Body] AccountsReactivateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounts/{id}")]
    Task<ApiResponse<Account>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/account/amendments/{amendmentId}")]
    Task<ApiResponse<EmbeddedFinanceAmendment>> GetAmendment(string amendmentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/account/wallet_info")]
    Task<ApiResponse<AccountWalletInfo>> GetWalletInfo([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/accounts/{id}/submit")]
    Task<ApiResponse<Account>> Submit(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/accounts/{id}/suspend")]
    Task<ApiResponse<List<Account>>> Suspend(string id, [Body] AccountsSuspendRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/accounts/{id}/update")]
    Task<ApiResponse<Account>> Update(string id, [Body] AccountsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
