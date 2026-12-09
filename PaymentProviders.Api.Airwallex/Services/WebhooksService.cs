using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class WebhooksService
{
    private readonly AirwallexTransport _transport;

    internal WebhooksService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Webhook. Creates a new Webhook and subscribes to a list of webhook events from Airwallex.</summary>
    public Task<AirwallexResponse<ApiWebhook>> CreateAsync(WebhooksCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Delete a Webhook. Deletes a Webhook. A deleted webhook will no longer receive webhook events of any Airwallex organisations or accounts.</summary>
    public Task<AirwallexResponse<ApiWebhookDelete>> DeleteAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Webhooks. Retrieves a list of Webhooks.</summary>
    public Task<AirwallexResponse<ApiWebhookPagination>> ListAsync(WebhooksListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Webhook. Retrieves the details of a Webhook.</summary>
    public Task<AirwallexResponse<ApiWebhook>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Webhook. Updates the attributes of an existing Webhook. Only updates to <c>url</c> are currently supported.</summary>
    public Task<AirwallexResponse<ApiWebhook>> UpdateAsync(string id, WebhooksUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
