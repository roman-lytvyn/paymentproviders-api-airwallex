using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSimulatedTerminalsApi
{
    [Post("/api/v1/simulation/pa/pos/terminals/confirm_payment_intent")]
    Task<ApiResponse<SimulationConfirmPaymentIntent>> ConfirrmPaymentIntent([Body] SimulatedTerminalsConfirrmPaymentIntentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/pa/pos/terminals/generate_activation_code")]
    Task<ApiResponse<SimulationGenerateActivationCode>> GeneerateActivationCode([Body] SimulatedTerminalsGeneerateActivationCodeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/simulation/pa/pos/terminals/payment_scenarios")]
    Task<ApiResponse<SimulationAvailableScenarioNames>> ListPaymentScenarios([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/pa/pos/terminals/turn_off")]
    Task<ApiResponse<SimulationTerminalStatus>> TurnOff([Body] SimulatedTerminalsTurnOffRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/pa/pos/terminals/turn_on")]
    Task<ApiResponse<SimulationTerminalStatus>> TurnOn([Body] SimulatedTerminalsTurnOnRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
