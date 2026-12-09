using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexGeneralLedgerAccountsApi
{
    [Post("/api/v1/accounting/gl_accounts/create")]
    Task<ApiResponse<GLAccount>> CreateGLAccount([Body] GeneralLedgerAccountsCreateGLAccountRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounting/gl_accounts")]
    Task<ApiResponse<GLAccountPagination>> ListGLAccounts([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounting/gl_accounts/{id}")]
    Task<ApiResponse<GLAccount>> GetGLAccount(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/accounting/gl_accounts/{id}/update")]
    Task<ApiResponse<GLAccount>> UpdateGLAccount(string id, [Body] GeneralLedgerAccountsUpdateGLAccountRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
