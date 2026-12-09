using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SimulatedDepositsService
{
    private readonly AirwallexTransport _transport;

    internal SimulatedDepositsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Global Account Deposit. You can use this endpoint to simulate deposits into your global account. This is only available in the sandbox environment.</summary>
    public Task<AirwallexResponse<SimulationGaDeposit>> CreateAsync(SimulatedDepositsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedDepositsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Reject a Direct Debit Deposit. Rejects a pending deposit by transitioning the direct debit deposit status from <c>PENDING</c> to <c>REJECTED</c>.</summary>
    public Task<AirwallexResponse<bool>> RejectAsync(string depositId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedDepositsApi.Reject(depositId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Reverse a Direct Debit Deposit. Creates a new direct debit deposit in the <c>SETTLED</c> state with an amount that offsets the original amount, i.e. negative value, and also deactivates the Linked Account. The original direct debit deposit will remain in the <c>SETTLED</c> state.</summary>
    public Task<AirwallexResponse<bool>> ReverseAsync(string depositId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedDepositsApi.Reverse(depositId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Settle a Direct Debit Deposit. Settles a pending deposit by transitioning the direct debit deposit status from <c>PENDING</c> to <c>SETTLED</c>.</summary>
    public Task<AirwallexResponse<bool>> SettleAsync(string depositId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedDepositsApi.Settle(depositId, _transport.Headers(requestOptions), cancellationToken));
}
