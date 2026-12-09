using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPaymentLinksApi
{
    [Post("/api/v1/pa/payment_links/{id}/activate")]
    Task<ApiResponse<PaymentLink>> Activate(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_links/create")]
    Task<ApiResponse<PaymentLink>> Create([Body] PaymentLinksCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_links/{id}/deactivate")]
    Task<ApiResponse<PaymentLink>> Deactivate(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_links")]
    Task<ApiResponse<PaymentLinksListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_links/{id}/notify_shopper")]
    Task<ApiResponse<string>> NotifyShopper(string id, [Body] PaymentLinksNotifyShopperRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_links/{id}")]
    Task<ApiResponse<PaymentLink>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_links/{id}/update")]
    Task<ApiResponse<PaymentLink>> Update(string id, [Body] PaymentLinksUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
