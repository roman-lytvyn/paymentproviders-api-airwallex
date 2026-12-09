using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SimulatedRequestsForInformationService
{
    private readonly AirwallexTransport _transport;

    internal SimulatedRequestsForInformationService(AirwallexTransport transport) => _transport = transport;

    /// <summary>3|Close an RFI. Use this endpoint to close an RFI.</summary>
    public Task<AirwallexResponse<SimulationRfiSession>> CloseAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedRequestsForInformationApi.Close(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create an RFI. Use this endpoint to create an RFI for specific type. The questions and related sources are simulated. All RFIs for specified type must be in <c>CLOSED</c> status.</summary>
    public Task<AirwallexResponse<SimulationRfiSession>> CreateRfiAsync(SimulatedRequestsForInformationCreateRfiRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedRequestsForInformationApi.CreateRfi(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Follow-up RFI. Use this endpoint to create a follow-up on an existing RFI. You can choose to retain the existing questions, append new ones, or both, depending on your testing needs.</summary>
    public Task<AirwallexResponse<SimulationRfiSession>> FollowupAsync(string id, SimulatedRequestsForInformationFollowupRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulatedRequestsForInformationApi.Followup(id, request, _transport.Headers(requestOptions), cancellationToken));
}
