using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PlatformChargesService
{
    private readonly AirwallexTransport _transport;

    internal PlatformChargesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Charge. Create a charge to be applied to a connected account.</summary>
    public Task<AirwallexResponse<Charge>> CreateAsync(PlatformChargesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformChargesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Charges. Get a list of charges created by your Airwallex account. The charges returned will be sorted by creation time.</summary>
    public Task<AirwallexResponse<PlatformChargesListResponse>> ListAsync(PlatformChargesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformChargesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Charge. Get the details of a charge that has previously been created. Supply the unique charge identifier that was returned at the time your created a new charge and Airwallex will return details of the corresponding charge.</summary>
    public Task<AirwallexResponse<Charge>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformChargesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
