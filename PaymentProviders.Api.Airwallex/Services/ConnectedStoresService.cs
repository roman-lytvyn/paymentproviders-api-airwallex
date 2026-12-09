using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ConnectedStoresService
{
    private readonly AirwallexTransport _transport;

    internal ConnectedStoresService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all Connected Stores. Get a list of connected stores based on the query parameters.</summary>
    public Task<AirwallexResponse<ConnectedStoresListResponse>> ListAsync(ConnectedStoresListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConnectedStoresApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Connected Store. Gets the details of a Connected Store object by unique identifier.</summary>
    public Task<AirwallexResponse<Store>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConnectedStoresApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
