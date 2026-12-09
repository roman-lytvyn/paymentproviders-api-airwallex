using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexProductsApi
{
    [Post("/api/v1/billing/products/create")]
    Task<ApiResponse<ProductResponse>> Create([Body] ProductsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/products")]
    Task<ApiResponse<CursorPaginationClientApiResponseProduct>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/products/{id}")]
    Task<ApiResponse<ProductResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/products/{id}/update")]
    Task<ApiResponse<ProductResponse>> Update(string id, [Body] ProductsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
