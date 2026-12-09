using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexGlobalAccountsApi
{
    [Get("/api/v1/global_accounts/{globalAccountId}/aliases")]
    Task<ApiResponse<PagedGlobalAccountAliasClient>> ListAliases(string globalAccountId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/global_accounts/{globalAccountId}/aliases/{id}/cancel")]
    Task<ApiResponse<GlobalAccountAliasClient>> AliasesCancel(string globalAccountId, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/global_accounts/{id}/close")]
    Task<ApiResponse<GlobalAccountClient>> Close(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/global_accounts/create")]
    Task<ApiResponse<ActiveGlobalAccount>> Create([Body] GlobalAccountsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/global_accounts/{globalAccountId}/aliases/create")]
    Task<ApiResponse<GlobalAccountAliasClient>> AliasesCreate(string globalAccountId, [Body] GlobalAccountsAliasesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/global_accounts/{id}/generate_statement_letter")]
    Task<ApiResponse<string>> GenerateStatementLetter(string id, [Body] GlobalAccountsGenerateStatementLetterRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/global_accounts/{globalAccountId}/aliases/{id}/initiate_port")]
    Task<ApiResponse<GlobalAccountAliasClient>> AliasesInitiatePort(string globalAccountId, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/global_accounts")]
    Task<ApiResponse<PagedGlobalAccount>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/global_accounts/{globalAccountId}/mandates")]
    Task<ApiResponse<GlobalAccountsListMandatesResponse>> ListMandates(string globalAccountId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/global_accounts/{id}/transactions")]
    Task<ApiResponse<GlobalAccountsListTransactionsResponse>> ListTransactions(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/global_accounts/{globalAccountId}/mandates/{id}/cancel")]
    Task<ApiResponse<bool>> MandatesCancel(string globalAccountId, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/global_accounts/{globalAccountId}/aliases/{id}/request_new_verification_code")]
    Task<ApiResponse<GlobalAccountAliasClient>> AliasesRequestNewVerificationCode(string globalAccountId, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/global_accounts/{id}")]
    Task<ApiResponse<GlobalAccountClient>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/global_accounts/{globalAccountId}/aliases/{id}")]
    Task<ApiResponse<GlobalAccountAliasClient>> GetAliases(string globalAccountId, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/global_accounts/{globalAccountId}/mandates/{id}")]
    Task<ApiResponse<DirectDebitOutMandate>> GetMandate(string globalAccountId, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/global_accounts/{globalAccountId}/aliases/{id}/submit_verification_code")]
    Task<ApiResponse<GlobalAccountAliasClient>> AliasesSubmitVerificationCode(string globalAccountId, string id, [Body] GlobalAccountsAliasesSubmitVerificationCodeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/global_accounts/{id}/update")]
    Task<ApiResponse<GlobalAccountClient>> Update(string id, [Body] GlobalAccountsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
