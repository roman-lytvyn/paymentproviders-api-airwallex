using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SubscriptionsService
{
    private readonly AirwallexTransport _transport;

    internal SubscriptionsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>5|Cancel a Subscription. Cancels a Subscription immediately and refunds based on specified proration behavior.</summary>
    public Task<AirwallexResponse<Subscription>> CancelAsync(string id, SubscriptionsCancelRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Cancel(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Subscription. Create a new Subscription for an existing Billing Customer to charge the customer on a recurring basis.</summary>
    public Task<AirwallexResponse<Subscription>> CreateAsync(SubscriptionsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Subscriptions. Retrieves a list of Subscriptions based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseSubscription>> ListAsync(SubscriptionsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|List all Subscription Items. Retrieves a list of Subscription Items based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseSubscriptionItem>> ListItemsAsync(string id, SubscriptionsListItemsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.ListItems(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Subscription. Retrieves the details of a Subscription using the given Subscription ID.</summary>
    public Task<AirwallexResponse<Subscription>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Retrieve a Subscription Item. Retrieves the details of a Subscription Item.</summary>
    public Task<AirwallexResponse<SubscriptionItem>> GetItemAsync(string id, string itemId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.GetItem(id, itemId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Subscription. Updates a Subscription. Only fields provided in the request are updated, while omitted fields remain unchanged. Array fields are fully replaced if included. Set a field to null or an empty string (for strings) to clear its value.</summary>
    public Task<AirwallexResponse<Subscription>> UpdateAsync(string id, SubscriptionsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
