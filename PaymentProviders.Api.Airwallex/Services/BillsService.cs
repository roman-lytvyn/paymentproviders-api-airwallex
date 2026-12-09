using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class BillsService
{
    private readonly AirwallexTransport _transport;

    internal BillsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Bill. Creates a new bill.</summary>
    public Task<AirwallexResponse<Bill>> CreateAsync(BillsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Bills. Returns a list of bills filtered by the specified query parameters.</summary>
    public Task<AirwallexResponse<BillPagination>> ListAsync(BillsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Mark Bill As Paid. Marks a bill as paid outside of Airwallex.</summary>
    public Task<AirwallexResponse<Bill>> MarkAsPaidAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillsApi.MarkAsPaid(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Bill. Retrieves the details of an existing bill.</summary>
    public Task<AirwallexResponse<Bill>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Update Bill Sync Status. Updates the sync status of a bill.</summary>
    public Task<AirwallexResponse<Bill>> SyncAsync(string id, BillsSyncRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillsApi.Sync(id, request, _transport.Headers(requestOptions), cancellationToken));
}
