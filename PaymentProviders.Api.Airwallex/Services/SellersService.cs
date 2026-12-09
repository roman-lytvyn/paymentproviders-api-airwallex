using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SellersService
{
    private readonly AirwallexTransport _transport;

    internal SellersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Seller. Creates a new seller for your MoR account.</summary>
    public Task<AirwallexResponse<SubsellerStatus>> CreateAsync(SellersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SellersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Deactivate a Seller. Deactivates an existing seller by unique identifier.</summary>
    public Task<AirwallexResponse<SubsellerStatus>> DeactivateAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SellersApi.Deactivate(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Seller. Retrieves details of a seller using the given seller unique identifier.</summary>
    public Task<AirwallexResponse<SubsellerDetailsResponse>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SellersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
