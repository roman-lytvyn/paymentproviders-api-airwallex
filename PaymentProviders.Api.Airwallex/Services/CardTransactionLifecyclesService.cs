using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class CardTransactionLifecyclesService
{
    private readonly AirwallexTransport _transport;

    internal CardTransactionLifecyclesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all Card Transaction Lifecycles. Retrieve a paginated list of lifecycles. Each lifecycle provides a network-level view of a payment with aggregated billing amounts. Use the <c>card_id</c> filter to narrow results to a specific card.</summary>
    public Task<AirwallexResponse<NonPciBookmarkedResultOfIssuingNonPciLifecycle>> ListAsync(CardTransactionLifecyclesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardTransactionLifecyclesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Card Transaction Lifecycle. Retrieve a single lifecycle by its unique identifier. The response includes aggregated billing amounts across all card transactions and transaction events in this lifecycle.</summary>
    public Task<AirwallexResponse<NonPciLifecycle>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardTransactionLifecyclesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
