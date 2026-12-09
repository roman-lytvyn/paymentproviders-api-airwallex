using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PurchaseOrdersService
{
    private readonly AirwallexTransport _transport;

    internal PurchaseOrdersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Purchase Order. Creates a new purchase order.</summary>
    public Task<AirwallexResponse<SpendPurchaseOrder>> CreateAsync(PurchaseOrdersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PurchaseOrdersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Purchase Orders. Returns a list of purchase orders filtered by the specified query parameters.</summary>
    public Task<AirwallexResponse<PurchaseOrderPagination>> ListAsync(PurchaseOrdersListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PurchaseOrdersApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Purchase Order. Retrieves the details of an existing purchase order.</summary>
    public Task<AirwallexResponse<SpendPurchaseOrder>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PurchaseOrdersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update Purchase Order Sync Status. Updates the sync status of a purchase order.</summary>
    public Task<AirwallexResponse<SpendPurchaseOrder>> SyncAsync(string id, PurchaseOrdersSyncRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PurchaseOrdersApi.Sync(id, request, _transport.Headers(requestOptions), cancellationToken));
}
