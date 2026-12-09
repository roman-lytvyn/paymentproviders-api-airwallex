using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSubscriptionsApi
{
    [Post("/api/v1/billing/subscriptions/{id}/cancel")]
    Task<ApiResponse<Subscription>> Cancel(string id, [Body] SubscriptionsCancelRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/subscriptions/create")]
    Task<ApiResponse<Subscription>> Create([Body] SubscriptionsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/subscriptions")]
    Task<ApiResponse<CursorPaginationClientApiResponseSubscription>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/subscriptions/{id}/items")]
    Task<ApiResponse<CursorPaginationClientApiResponseSubscriptionItem>> ListItems(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/subscriptions/{id}")]
    Task<ApiResponse<Subscription>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/subscriptions/{id}/items/{itemId}")]
    Task<ApiResponse<SubscriptionItem>> GetItem(string id, string itemId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/subscriptions/{id}/update")]
    Task<ApiResponse<Subscription>> Update(string id, [Body] SubscriptionsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
