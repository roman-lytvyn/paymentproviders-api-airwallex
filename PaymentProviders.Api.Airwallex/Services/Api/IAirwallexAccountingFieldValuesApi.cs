using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexAccountingFieldValuesApi
{
    [Post("/api/v1/accounting/accounting_field_values/create")]
    Task<ApiResponse<AccountingFieldValue>> Create([Body] AccountingFieldValuesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounting/accounting_field_values")]
    Task<ApiResponse<AccountingFieldValuePagination>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounting/accounting_field_values/{id}")]
    Task<ApiResponse<AccountingFieldValue>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/accounting/accounting_field_values/{id}/update")]
    Task<ApiResponse<AccountingFieldValue>> Update(string id, [Body] AccountingFieldValuesUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
