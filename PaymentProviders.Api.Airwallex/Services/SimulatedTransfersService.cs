using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SimulatedTransfersService
{
    private readonly AirwallexTransport _transport;

    internal SimulatedTransfersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Transition Transfer Status. You can use this endpoint to simulate the status transition of your transfer. This is only available in the Sandbox environment. Learn about the transfer status lifecycle.</summary>
    public Task<AirwallexResponse<SimulationTransfer>> TransitionAsync(string id, SimulatedTransfersTransitionRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedTransfersApi.Transition(id, request, _transport.Headers(requestOptions), cancellationToken));
}
