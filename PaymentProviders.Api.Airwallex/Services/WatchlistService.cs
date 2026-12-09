using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class WatchlistService
{
    private readonly AirwallexTransport _transport;

    internal WatchlistService(AirwallexTransport transport) => _transport = transport;

    /// <summary>4|Add an Item to the Watchlist. Add an item to the Watchlist.</summary>
    public Task<AirwallexResponse<ListItem>> CreateAsync(WatchlistCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WatchlistApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|List all Items. Get list of items with optional filters, sorted by the item creation date in descending order.</summary>
    public Task<AirwallexResponse<ListCursorBasedPagedQueryResult>> ListAsync(WatchlistListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WatchlistApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve an Item. Get a specific Watchlist item by specifying the Airwallex item_id.</summary>
    public Task<AirwallexResponse<ListItem>> GetAsync(string itemId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WatchlistApi.Get(itemId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Update an Item. Edit an existing Watchlist item stored on the Airwallex platform.</summary>
    public Task<AirwallexResponse<ListItem>> UpdateAsync(string itemId, WatchlistUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WatchlistApi.Update(itemId, request, _transport.Headers(requestOptions), cancellationToken));
}
