using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class RefundsService
{
    private readonly AirwallexTransport _transport;

    internal RefundsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Refund. Create a Refund against a Payment Intent/Payment Attempt.</summary>
    public Task<AirwallexResponse<Refund>> CreateAsync(RefundsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Refunds. List all Refunds.</summary>
    public Task<AirwallexResponse<RefundsListResponse>> ListAsync(RefundsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Refund. Retrieve a Refund by unique identifier.</summary>
    public Task<AirwallexResponse<Refund>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
