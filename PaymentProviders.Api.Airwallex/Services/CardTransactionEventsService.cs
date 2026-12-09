using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class CardTransactionEventsService
{
    private readonly AirwallexTransport _transport;

    internal CardTransactionEventsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all Card Transaction Events. Retrieve a paginated list of transaction events. Each event includes its type, subtype, process result, and per-event amounts. Use the <c>lifecycle_id</c> or <c>card_transaction_id</c> filter to trace the sequence of events within a specific lifecycle or card transaction.</summary>
    public Task<AirwallexResponse<NonPciBookmarkedResultOfIssuingNonPciTransactionEvent>> ListAsync(CardTransactionEventsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardTransactionEventsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Card Transaction Event. Retrieve a single transaction event by its unique identifier. The response includes the event type, subtype, process result, failure reason (if declined), and per-event billing and transaction amounts.</summary>
    public Task<AirwallexResponse<NonPciTransactionEvent>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardTransactionEventsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
