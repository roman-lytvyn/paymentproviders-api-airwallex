using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexTaxCodesApi
{
    [Post("/api/v1/accounting/tax_codes/create")]
    Task<ApiResponse<TaxCode>> Create([Body] TaxCodesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounting/tax_codes")]
    Task<ApiResponse<TaxCodePagination>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounting/tax_codes/{id}")]
    Task<ApiResponse<TaxCode>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/accounting/tax_codes/{id}/update")]
    Task<ApiResponse<TaxCode>> Update(string id, [Body] TaxCodesUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
