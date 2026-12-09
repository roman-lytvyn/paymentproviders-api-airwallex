using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPaymentMethodsApi
{
    [Post("/api/v1/pa/payment_methods/create")]
    Task<ApiResponse<PaymentMethod>> Create([Body] PaymentMethodsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_methods/{id}/disable")]
    Task<ApiResponse<PaymentMethod>> Disable(string id, [Body] PaymentMethodsDisableRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_methods")]
    Task<ApiResponse<PaymentMethodsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_methods/{id}")]
    Task<ApiResponse<PaymentMethod>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_methods/{id}/update")]
    Task<ApiResponse<PaymentMethod>> Update(string id, [Body] PaymentMethodsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
