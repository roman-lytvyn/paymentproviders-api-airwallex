using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SimulatedBillingService
{
    private readonly AirwallexTransport _transport;

    internal SimulatedBillingService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Fail Next Autocharge. Use this endpoint to simulate the failure of the next auto charge execution of a payment source. This will cause the next scheduled auto-charge to fail, allowing you to test error handling and retry logic in your billing workflows. This is only available in the Sandbox environment.</summary>
    public Task<AirwallexResponse<SimulationSandboxOnlyPaymentSource>> FailPaymentSourceNextAutochargeAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedBillingApi.FailPaymentSourceNextAutocharge(id, _transport.Headers(requestOptions), cancellationToken));
}
