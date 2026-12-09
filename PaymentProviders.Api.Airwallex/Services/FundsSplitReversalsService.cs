using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class FundsSplitReversalsService
{
    private readonly AirwallexTransport _transport;

    internal FundsSplitReversalsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Funds Split Reversal. Initiate a Funds Split Reversal to take money back from a connected account. You must specify a Funds Split as the source of reversal. When reversing a Funds Split, You can optionally reverse part of it. You can do so as many times as you wish until the entire Funds Split has been reversed. Once entirely reversed, a Funds Split can’t be reversed again. This method will return an error when called on an already-reversed Funds Split, or when trying to reverse more money than is left on a Funds Split.</summary>
    public Task<AirwallexResponse<FundsSplitReversal>> CreateAsync(FundsSplitReversalsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FundsSplitReversalsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Funds Split Reversals. List all Funds Split Reversals.</summary>
    public Task<AirwallexResponse<FundsSplitReversalsListResponse>> ListAsync(string fundsSplitId, FundsSplitReversalsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FundsSplitReversalsApi.List(AirwallexQuery.From(options?.ToQuery()).Add("funds_split_id", fundsSplitId).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Funds Split Reversal. Retrieve a Funds Split Reversal by unique identifier.</summary>
    public Task<AirwallexResponse<FundsSplitReversal>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FundsSplitReversalsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
