using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexBillingCheckoutsApi
{
    [Post("/api/v1/billing/billing_checkouts/{id}/cancel")]
    Task<ApiResponse<Checkout>> Cancel(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/billing_checkouts/create")]
    Task<ApiResponse<Checkout>> Create([Body] BillingCheckoutsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/billing_checkouts")]
    Task<ApiResponse<CursorPaginationClientApiResponseBillingCheckout>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/billing_checkouts/{id}")]
    Task<ApiResponse<Checkout>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/billing_checkouts/{id}/update")]
    Task<ApiResponse<Checkout>> Update(string id, [Body] BillingCheckoutsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
