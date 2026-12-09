using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class CardTransactionsService
{
    private readonly AirwallexTransport _transport;

    internal CardTransactionsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all Card Transactions. Retrieve a paginated list of card transactions. Each card transaction includes its status, fund direction, merchant details, and aggregated billing amounts. Use the <c>lifecycle_id</c> filter to retrieve all card transactions within a specific lifecycle, or <c>status</c> to filter by transaction status.</summary>
    public Task<AirwallexResponse<NonPciBookmarkedResultOfIssuingNonPciCardTransaction>> ListAsync(CardTransactionsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardTransactionsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Card Transaction. Retrieve a single card transaction by its unique identifier. The response includes the current status, fund direction, merchant details, and aggregated billing amounts.</summary>
    public Task<AirwallexResponse<NonPciCardTransaction>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardTransactionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
