using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PSPSettlementIntentsService
{
    private readonly AirwallexTransport _transport;

    internal PSPSettlementIntentsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>6|Cancel a PSP Settlement Intent. Use this endpoint to cancel a PSP Settlement intent. If the PSP settlement intent has been cancelled already or matched or settled with the corresponding PSP settlement deposit, then it cannot be cancelled.</summary>
    public Task<AirwallexResponse<SettlementIntent>> CancelAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementIntentsApi.Cancel(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a PSP Settlement Intent. Use this endpoint to share data with Airwallex on the *settlement* to be deposited by the PSP. Data on a PSP Settlement should be shared with Airwallex before the pay-in PSP deposits funds into the holding account. PSP settlement intent is created with initial status <c>NEW</c>.</summary>
    public Task<AirwallexResponse<SettlementIntent>> CreatePspSettlementAsync(PSPSettlementIntentsCreatePspSettlementRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementIntentsApi.CreatePspSettlement(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all PSP Settlement Intents. Get a list of PSP settlement intents created by your account. The intents returned are sorted by creation time in descending order.</summary>
    public Task<AirwallexResponse<PSPSettlementIntentsListPspSettlementResponse>> ListPspSettlementAsync(PSPSettlementIntentsListPspSettlementOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementIntentsApi.ListPspSettlement(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a PSP Settlement Intent. Get details for a PSP settlement intent by specifying the intent unique identifier.</summary>
    public Task<AirwallexResponse<SettlementIntent>> GetPspSettlementAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementIntentsApi.GetPspSettlement(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Submit a PSP Settlement Intent. Submit a PSP settlement intent. This means all PSP settlement split information for a PSP settlement intent has been provided, and it is ready to be matched with a PSP settlement deposit.</summary>
    public Task<AirwallexResponse<SettlementIntent>> SubmitAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementIntentsApi.Submit(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a PSP Settlement Intent. Use this endpoint to update a PSP settlement intent data. PSP settlement intent values can only be updated if the current status is <c>NEW</c>, <c>ACTION_REQUIRED</c> or <c>SUBMITTED</c>. Updating any of the fields <c>associate_by_deposit_ids</c>, <c>currency</c>, <c>global_account_id</c> or <c>settlement_reference</c> on a PSP settlement intent in status <c>ACTION_REQUIRED</c> changes the status to <c>SUBMITTED</c>.</summary>
    public Task<AirwallexResponse<SettlementIntent>> UpdatePspSettlementAsync(string id, PSPSettlementIntentsUpdatePspSettlementRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementIntentsApi.UpdatePspSettlement(id, request, _transport.Headers(requestOptions), cancellationToken));
}
