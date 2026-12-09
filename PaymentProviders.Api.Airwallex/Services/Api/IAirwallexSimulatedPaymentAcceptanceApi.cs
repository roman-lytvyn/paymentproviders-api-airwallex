using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSimulatedPaymentAcceptanceApi
{
    [Post("/api/v1/simulation/pa/payment_disputes/create")]
    Task<ApiResponse<SimulationPaymentDispute>> CreateDispute([Body] SimulatedPaymentAcceptanceCreateDisputeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/pa/shopper_actions/{action}")]
    Task<ApiResponse<string>> CreateShopperAction(string action, [Body] SimulatedPaymentAcceptanceCreateShopperActionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/pa/payment_disputes/{id}/escalate")]
    Task<ApiResponse<SimulationPaymentDispute>> EscalateDispute(string id, [Body] SimulatedPaymentAcceptanceEscalateDisputeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/pa/payment_disputes/{id}/resolve")]
    Task<ApiResponse<SimulationPaymentDispute>> ResolveDispute(string id, [Body] SimulatedPaymentAcceptanceResolveDisputeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
