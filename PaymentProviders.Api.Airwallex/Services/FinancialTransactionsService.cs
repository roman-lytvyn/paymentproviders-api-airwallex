using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class FinancialTransactionsService
{
    private readonly AirwallexTransport _transport;

    internal FinancialTransactionsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all Financial Transactions. Get a list of financial transactions that contributed to the Airwallex account balance from a specified creation date/time, with optional filters on end creation date/time, batch_id and status.</summary>
    public Task<AirwallexResponse<FinancialTransactionsListResponse>> ListAsync(FinancialTransactionsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FinancialTransactionsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Financial Transaction. Get a specific financial transaction by an Airwallex financial transaction unique identifier.</summary>
    public Task<AirwallexResponse<CoreBankingFinancialTransaction>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FinancialTransactionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
