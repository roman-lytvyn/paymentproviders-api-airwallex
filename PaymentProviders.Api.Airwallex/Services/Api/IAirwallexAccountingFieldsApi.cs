using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexAccountingFieldsApi
{
    [Post("/api/v1/accounting/accounting_fields/create")]
    Task<ApiResponse<AccountingField>> Create([Body] AccountingFieldsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounting/accounting_fields")]
    Task<ApiResponse<AccountingFieldPagination>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounting/accounting_fields/{id}")]
    Task<ApiResponse<AccountingField>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/accounting/accounting_fields/{id}/update")]
    Task<ApiResponse<AccountingField>> Update(string id, [Body] AccountingFieldsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
