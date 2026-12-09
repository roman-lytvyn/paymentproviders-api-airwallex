using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class CustomerBalanceTransactionsService
{
    private readonly AirwallexTransport _transport;

    internal CustomerBalanceTransactionsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Retrieve a Customer Balance Transaction. Retrieve a Customer Balance Transaction by unique ID.</summary>
    public Task<AirwallexResponse<CustomerBalanceTransactionResponse>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerBalanceTransactionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
