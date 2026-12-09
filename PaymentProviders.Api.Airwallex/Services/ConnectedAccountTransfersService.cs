using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ConnectedAccountTransfersService
{
    private readonly AirwallexTransport _transport;

    internal ConnectedAccountTransfersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Connected Account Transfer. Initiate a new connected account transfer to send funds from your Airwallex account to a connected account. Your Airwallex balance must cover the transfer amount or you will receive an “Insufficient Funds” error message.</summary>
    public Task<AirwallexResponse<ConnectedAccountTransfer>> CreateAsync(ConnectedAccountTransfersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConnectedAccountTransfersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Connected Account Transfers. Get a list of connected account transfers created by your Airwallex account. The transfers returned are sorted by creation time.</summary>
    public Task<AirwallexResponse<ConnectedAccountTransfersListResponse>> ListAsync(ConnectedAccountTransfersListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConnectedAccountTransfersApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Connected Account Transfer. Get transaction details for a connected account transfer by specifying the transfer unique identifier.</summary>
    public Task<AirwallexResponse<ConnectedAccountTransfer>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConnectedAccountTransfersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
