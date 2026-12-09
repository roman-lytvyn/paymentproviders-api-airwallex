using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPaymentSourcesApi
{
    [Post("/api/v1/billing/payment_sources/create")]
    Task<ApiResponse<BillingPaymentSource>> Create([Body] PaymentSourcesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/payment_sources")]
    Task<ApiResponse<CursorPaginationClientApiResponsePaymentSource>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/payment_sources/{id}")]
    Task<ApiResponse<BillingPaymentSource>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
