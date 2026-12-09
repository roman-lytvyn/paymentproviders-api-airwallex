using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SimulatedPaymentAcceptanceService
{
    private readonly AirwallexTransport _transport;

    internal SimulatedPaymentAcceptanceService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|Create a Payment Dispute. By creating a dispute, we raise a dispute for the merchant to respond.</summary>
    public Task<AirwallexResponse<SimulationPaymentDispute>> CreateDisputeAsync(SimulatedPaymentAcceptanceCreateDisputeRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedPaymentAcceptanceApi.CreateDispute(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Simulate a Shopper Action. You can use this endpoint to simulate the shopper actions after obtaining a redirect URL for a PaymentIntent or PaymentConsent. Upon successful simulation of a shopper action on the given URL, a response with HTTP status <c>200 OK</c> and empty body will be returned. This endpoint is only available in the sandbox environment.</summary>
    public Task<AirwallexResponse> CreateShopperActionAsync(string action, SimulatedPaymentAcceptanceCreateShopperActionRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.SimulatedPaymentAcceptanceApi.CreateShopperAction(action, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Escalate a Payment Dispute. By escalating a dispute, the evidence provided by the merchant is declined, and the dispute is escalated to the next stage.</summary>
    public Task<AirwallexResponse<SimulationPaymentDispute>> EscalateDisputeAsync(string id, SimulatedPaymentAcceptanceEscalateDisputeRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedPaymentAcceptanceApi.EscalateDispute(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Resolve a Payment Dispute. By resolving a dispute, the dispute transitions to the final status. - When <c>in_favor_of</c> = <c>MERCHANT</c>, the dispute becomes <c>WON</c> or <c>REVERSED</c> - When <c>in_favor_of</c> = <c>CUSTOMER</c>, the dispute becomes <c>LOST</c>.</summary>
    public Task<AirwallexResponse<SimulationPaymentDispute>> ResolveDisputeAsync(string id, SimulatedPaymentAcceptanceResolveDisputeRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedPaymentAcceptanceApi.ResolveDispute(id, request, _transport.Headers(requestOptions), cancellationToken));
}
