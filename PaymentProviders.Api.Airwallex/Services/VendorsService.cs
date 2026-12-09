using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class VendorsService
{
    private readonly AirwallexTransport _transport;

    internal VendorsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Vendor. Creates a new vendor.</summary>
    public Task<AirwallexResponse<Vendor>> CreateAsync(VendorsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Vendors. Returns a list of vendors filtered by the specified query parameters.</summary>
    public Task<AirwallexResponse<VendorPagination>> ListAsync(VendorsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Vendor. Retrieves the details of an existing vendor.</summary>
    public Task<AirwallexResponse<Vendor>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update Vendor Sync Status. Updates the sync status of a vendor.</summary>
    public Task<AirwallexResponse<Vendor>> SyncAsync(string id, VendorsSyncRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Sync(id, request, _transport.Headers(requestOptions), cancellationToken));
}
