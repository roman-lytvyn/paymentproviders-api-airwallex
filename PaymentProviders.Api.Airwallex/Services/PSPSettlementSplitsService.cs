using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PSPSettlementSplitsService
{
    private readonly AirwallexTransport _transport;

    internal PSPSettlementSplitsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>5|Cancel a PSP Settlement Split. If the PSP settlement split has not yet been matched, it can be cancelled (for example, if data had been shared wrongly previously.) After cancelling, the associated PSP settlement intent status becomes <c>NEW</c>. A new PSP settlement split should be created after cancellation to ensure all funds in the holding account are allocated to a seller, and the PSP settlement intent should be submitted again.</summary>
    public Task<AirwallexResponse<SettlementSplit>> CancelAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementSplitsApi.Cancel(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|List all PSP Settlement Splits. Get list of PSP settlement splits created by your account. The splits returned are sorted by creation time in descending order.</summary>
    public Task<AirwallexResponse<PSPSettlementSplitsListPspSettlementResponse>> ListPspSettlementAsync(PSPSettlementSplitsListPspSettlementOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementSplitsApi.ListPspSettlement(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Release a PSP Settlement Split. Release the split when your Platform considers a seller ready to receive funds (for example, when a shopper has received goods). Funds are deducted from the holding account's balance, and are credited to the available balance of the respective seller connected accounts. Releasing a credit split results in net movement of funds from the holding account to the seller wallet. Releasing a debit split results in movement of funds in the opposite direction (from the connected account to the holding account). Status of the split is moved to state <c>PENDING</c> first when we receive the request and then updated as <c>SETTLED</c> when the funds movement between holding account and target account completed successfully.</summary>
    public Task<AirwallexResponse<SettlementSplit>> ReleaseAsync(string id, PSPSettlementSplitsReleaseRequest? request = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementSplitsApi.Release(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a PSP Settlement Split. Get details for a PSP settlement split by specifying the split unique identifier.</summary>
    public Task<AirwallexResponse<SettlementSplit>> GetPspSettlementAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementSplitsApi.GetPspSettlement(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Split a PSP Settlement Intent. Use this endpoint to share data with Airwallex on the *funds* to be transferred to or from a target account as part of the PSP Settlement. When <c>settlement_type</c> is <c>CREDIT</c>, this is a payment to the target account. When <c>settlement_type</c> is <c>DEBIT</c>, this is a refund or chargeback. Data on the amounts within a PSP Settlement should be shared with Airwallex before funds from the pay-in PSP settle in the holding account. Each PSP settlement split is created with an initial status of <c>NEW</c>.</summary>
    public Task<AirwallexResponse<CreateIntentSplit>> PspSettlementIntentAsync(string pspSettlementIntentId, PSPSettlementSplitsPspSettlementIntentRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PSPSettlementSplitsApi.PspSettlementIntent(pspSettlementIntentId, request, _transport.Headers(requestOptions), cancellationToken));
}
