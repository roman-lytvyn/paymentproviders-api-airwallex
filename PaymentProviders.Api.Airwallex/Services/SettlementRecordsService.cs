using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SettlementRecordsService
{
    private readonly AirwallexTransport _transport;

    internal SettlementRecordsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|List all Settlement Records. Get Settlement Records by specifying the settlement (batch) unique identifier or payment intent unique identifier.</summary>
    public Task<AirwallexResponse<SettlementRecordsListResponse>> ListAsync(SettlementRecordsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementRecordsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
