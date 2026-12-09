using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SimulatedAccountsService
{
    private readonly AirwallexTransport _transport;

    internal SimulatedAccountsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Approve an Account Amendment. Use this endpoint to approve an account amendment in PENDING status. Please note that the action is asynchronous and may take some time to complete. This endpoint does not guarantee an immediate status change upon request.</summary>
    public Task<AirwallexResponse<SimulationAmendment>> ApproveAmendmentAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedAccountsApi.ApproveAmendment(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Reject an Account Amendment. Use this endpoint to reject an account amendment in PENDING status. Please note that the action is asynchronous and may take some time to complete. This endpoint does not guarantee an immediate status change upon request.</summary>
    public Task<AirwallexResponse<SimulationAmendment>> RejectAmendmentAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedAccountsApi.RejectAmendment(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Update Status of Connected Account. Use this endpoint to transition the status of a connected account to one of the following: ACTIVE, SUSPENDED. The connected account must be in the SUBMITTED state to transition statuses. Learn about the connected account status lifecycle.</summary>
    public Task<AirwallexResponse<SimulationAccount>> UpdateStatusAsync(string accountId, SimulatedAccountsUpdateStatusRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedAccountsApi.UpdateStatus(accountId, request, _transport.Headers(requestOptions), cancellationToken));
}
