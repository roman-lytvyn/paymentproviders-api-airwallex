using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class BillingTransactionsService
{
    private readonly AirwallexTransport _transport;

    internal BillingTransactionsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all Billing Transactions. Retrieves a list of Billing Transactions based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseTransaction>> ListAsync(BillingTransactionsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingTransactionsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Billing Transaction. Retrieves the details of a Billing Transaction.</summary>
    public Task<AirwallexResponse<Transaction>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingTransactionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
