using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class BalancesService
{
    private readonly AirwallexTransport _transport;

    internal BalancesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|List all Current Balances. Get *available* and *pending* balances for every currency.</summary>
    public Task<AirwallexResponse<List<CoreBankingWalletBalance>>> ListCurrentAsync(BalancesListCurrentOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BalancesApi.ListCurrent(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve the Balance History. Get balance history for an account based on the transaction currency. The response contains records where each record represents a change to the balance. You can filter results using the date range parameters, <c>from_post_at</c> and <c>to_post_at</c>, representing the time the balance change occurred in your Wallet. The date range should be within 7 days when using <c>page_num</c> to paginate through history. Alternatively, you can paginate using the <c>page</c> parameter to retrieve either the previous page or the next page of results.</summary>
    public Task<AirwallexResponse<BalancesListHistoryResponse>> ListHistoryAsync(BalancesListHistoryOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BalancesApi.ListHistory(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
