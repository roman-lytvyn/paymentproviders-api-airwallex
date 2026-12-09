using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexWebhooksApi
{
    [Post("/api/v1/webhooks/create")]
    Task<ApiResponse<ApiWebhook>> Create([Body] WebhooksCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/webhooks/{id}/delete")]
    Task<ApiResponse<ApiWebhookDelete>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/webhooks")]
    Task<ApiResponse<ApiWebhookPagination>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/webhooks/{id}")]
    Task<ApiResponse<ApiWebhook>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/webhooks/{id}/update")]
    Task<ApiResponse<ApiWebhook>> Update(string id, [Body] WebhooksUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
