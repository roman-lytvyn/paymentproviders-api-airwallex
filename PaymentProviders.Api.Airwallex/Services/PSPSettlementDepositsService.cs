using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PSPSettlementDepositsService
{
    private readonly AirwallexTransport _transport;

    internal PSPSettlementDepositsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|List all PSP Settlement Deposits. Get a list of PSP settlement deposits sent to your account. The deposits returned are sorted by deposit time in descending order.</summary>
    public Task<AirwallexResponse<SettlementDeposit>> ListPspSettlementAsync(PSPSettlementDepositsListPspSettlementOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementDepositsApi.ListPspSettlement(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
