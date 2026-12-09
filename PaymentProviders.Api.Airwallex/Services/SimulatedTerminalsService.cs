using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SimulatedTerminalsService
{
    private readonly AirwallexTransport _transport;

    internal SimulatedTerminalsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>4|Confirm Payment Using a Scenario. Confirm the current terminal's linked payment using a specific scenario.</summary>
    public Task<AirwallexResponse<SimulationConfirmPaymentIntent>> ConfirrmPaymentIntentAsync(SimulatedTerminalsConfirrmPaymentIntentRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedTerminalsApi.ConfirrmPaymentIntent(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Generate an Activation Code. Generates an activation code for the terminal owner to enter in the Airwallex web app to activate the terminal device.</summary>
    public Task<AirwallexResponse<SimulationGenerateActivationCode>> GeneerateActivationCodeAsync(SimulatedTerminalsGeneerateActivationCodeRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedTerminalsApi.GeneerateActivationCode(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|List all Available Payment Scenarios. Retrieves all payment scenarios supported by the sandbox environment for in-person payment flows.</summary>
    public Task<AirwallexResponse<SimulationAvailableScenarioNames>> ListPaymentScenariosAsync(AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedTerminalsApi.ListPaymentScenarios(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Turn Off a Terminal. Turns off the terminal device.</summary>
    public Task<AirwallexResponse<SimulationTerminalStatus>> TurnOffAsync(SimulatedTerminalsTurnOffRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedTerminalsApi.TurnOff(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Turn on a Terminal. Turns on the terminal device.</summary>
    public Task<AirwallexResponse<SimulationTerminalStatus>> TurnOnAsync(SimulatedTerminalsTurnOnRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedTerminalsApi.TurnOn(request, _transport.Headers(requestOptions), cancellationToken));
}
