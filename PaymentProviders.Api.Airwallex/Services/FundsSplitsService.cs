using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class FundsSplitsService
{
    private readonly AirwallexTransport _transport;

    internal FundsSplitsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Funds Split. Start dividing the funds you are collecting by creating a Funds Split. A Funds Split can be created only after the Payment Intent succeeds and before funds settlement. Subscribe to <c>payment_intent.succeeded</c> webhook to confirm if the payment was successful or alternatively provide <c>funds_split_data</c> directly in Create/Confirm/Capture a Payment Intent request. The destination account has to pass KYC to be able to receive fund splits The <c>auto_release</c> flag controls at what point the split funds will be released and settled to the destination. The behavior is as follows: \* true(default) - Automatically release the split funds following the standard settlement mode. \* false - Release split funds as a separate manual process by calling release.</summary>
    public Task<AirwallexResponse<FundSplit>> CreateAsync(FundsSplitsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FundsSplitsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Funds Splits. List all Fund Splits.</summary>
    public Task<AirwallexResponse<FundsSplitsListResponse>> ListAsync(string sourceId, string sourceType, FundsSplitsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FundsSplitsApi.List(AirwallexQuery.From(options?.ToQuery()).Add("source_id", sourceId).Add("source_type", sourceType).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Release a Funds Split. Call this endpoint when you are ready to let the funds arrive at the destination. A Funds Split is capturable if <c>auto_release=false</c>.</summary>
    public Task<AirwallexResponse<FundSplit>> ReleaseAsync(string id, FundsSplitsReleaseRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FundsSplitsApi.Release(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Funds Split. Retrieve a Funds Split by unique identifier.</summary>
    public Task<AirwallexResponse<FundSplit>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FundsSplitsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
