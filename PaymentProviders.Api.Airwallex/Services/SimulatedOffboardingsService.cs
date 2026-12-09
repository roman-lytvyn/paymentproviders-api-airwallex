using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SimulatedOffboardingsService
{
    private readonly AirwallexTransport _transport;

    internal SimulatedOffboardingsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Cancel an Offboarding. Use this endpoint to simulate cancelling the offboarding of a connected account.</summary>
    public Task<AirwallexResponse<SimulationSandboxOnlyOffboarding>> CancelAsync(string accountId, string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedOffboardingsApi.Cancel(accountId, id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Complete an Offboarding. Use this endpoint to simulate completing the offboarding of a connected account.</summary>
    public Task<AirwallexResponse<SimulationSandboxOnlyOffboarding>> CompleteAsync(string accountId, string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedOffboardingsApi.Complete(accountId, id, _transport.Headers(requestOptions), cancellationToken));
}
