using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class MetersService
{
    private readonly AirwallexTransport _transport;

    internal MetersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>6|Archive a Meter. Archive a Meter. The meter will no longer be available to be linked to new Prices. It can be archived only when there is no linked active price.</summary>
    public Task<AirwallexResponse<Meter>> ArchiveAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MetersApi.Archive(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Meter. Create a new Meter object.</summary>
    public Task<AirwallexResponse<Meter>> CreateAsync(MetersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MetersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Meters. Retrieves a list of Meters based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseMeter>> ListAsync(MetersListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MetersApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Retrieve Summaries of a Meter. Calculates the result of a Meter for a customer for a given time period.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseMeterSummary>> ListSummariesAsync(string id, string billingCustomerId, string fromHappenedAt, string toHappenedAt, MetersListSummariesOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MetersApi.ListSummaries(id, AirwallexQuery.From(options?.ToQuery()).Add("billing_customer_id", billingCustomerId).Add("from_happened_at", fromHappenedAt).Add("to_happened_at", toHappenedAt).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Restore a Meter. Restore a Meter. The meter will be available to be linked to new Prices.</summary>
    public Task<AirwallexResponse<Meter>> RestoreAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MetersApi.Restore(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Meter. Retrieves the details of a Meter.</summary>
    public Task<AirwallexResponse<Meter>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MetersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Meter. Update a meter.</summary>
    public Task<AirwallexResponse<Meter>> UpdateAsync(string id, MetersUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MetersApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
