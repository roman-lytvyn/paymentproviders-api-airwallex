using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SimulatedIssuingService
{
    private readonly AirwallexTransport _transport;

    internal SimulatedIssuingService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|Capture the Card Transaction Lifecycle. Capture a card transaction lifecycle using the given lifecycle ID. This is only available in the sandbox environment.</summary>
    public Task<AirwallexResponse<SimulationTransaction>> CaptureTransactionAsync(string cardTransactionLifecycleId, SimulatedIssuingCaptureTransactionRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedIssuingApi.CaptureTransaction(cardTransactionLifecycleId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Transaction for the Provided Card. Creates a transaction for the card_id (or card_number) provided, but does not capture the transaction. This is only available in the sandbox environment.</summary>
    public Task<AirwallexResponse<SimulationTransaction>> CreateAsync(SimulatedIssuingCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedIssuingApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Send Threeds Notification for the Provided Card. Use this endpoint to send a threeds delegation mode notification for the provided card. Please note that this account must enable threeds delegation mode in notification configuration. This is only available in sandbox environment.</summary>
    public Task<AirwallexResponse<SimulationThreedsNotification>> NotifyThreedsAsync(SimulatedIssuingNotifyThreedsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedIssuingApi.NotifyThreeds(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Pass Review Stage of a Cardholder. Use this endpoint to bypass the RFI process. Learn about the cardholder status and Handle Cardholder Request for Information (RFI). This is only available in the sandbox environment.</summary>
    public Task<AirwallexResponse<bool>> PassReviewCardholderAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedIssuingApi.PassReviewCardholder(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Refund a Transaction for the Provided Card. Refunds a transaction. This is only available in the sandbox environment.</summary>
    public Task<AirwallexResponse<SimulationTransaction>> RefundAsync(SimulatedIssuingRefundRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedIssuingApi.Refund(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Reverse the Card Transaction Lifecycle with the Provided Id. Reverse a card transaction lifecycle. This is only available in the sandbox environment.</summary>
    public Task<AirwallexResponse<SimulationTransaction>> ReverseTransactionAsync(string cardTransactionLifecycleId, SimulatedIssuingReverseTransactionRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedIssuingApi.ReverseTransaction(cardTransactionLifecycleId, request, _transport.Headers(requestOptions), cancellationToken));
}
