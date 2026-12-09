using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SimulatedLinkedAccountsService
{
    private readonly AirwallexTransport _transport;

    internal SimulatedLinkedAccountsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Accept a Mandate. Accept a Mandate by transitioning the mandate status from <c>PROCESSING</c> to <c>ACTIVE</c>.</summary>
    public Task<AirwallexResponse<bool>> AcceptMandateAsync(string linkedAccountId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedLinkedAccountsApi.AcceptMandate(linkedAccountId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Cancel a Mandate. Cancel a Mandate by transitioning the mandate status from <c>PROCESSING</c> or <c>ACTIVE</c> to <c>INACTIVE</c>.</summary>
    public Task<AirwallexResponse<bool>> CancelMandateAsync(string linkedAccountId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedLinkedAccountsApi.CancelMandate(linkedAccountId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Fail a Micro Deposits Verification. Fail a Micro Deposits verification by transitioning the Linked Account status from <c>REQUIRES_ACTION</c> to <c>FAILED</c> with the reason <c>MICRO_DEPOSIT_FAILED</c>.</summary>
    public Task<AirwallexResponse<bool>> FailMicrodepositsAsync(string linkedAccountId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedLinkedAccountsApi.FailMicrodeposits(linkedAccountId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Reject a Mandate. Reject a Mandate by transitioning the mandate status from <c>PROCESSING</c> to <c>INACTIVE</c>.</summary>
    public Task<AirwallexResponse<bool>> RejectMandateAsync(string linkedAccountId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedLinkedAccountsApi.RejectMandate(linkedAccountId, _transport.Headers(requestOptions), cancellationToken));
}
