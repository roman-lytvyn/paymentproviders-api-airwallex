using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class DigitalWalletTokensService
{
    private readonly AirwallexTransport _transport;

    internal DigitalWalletTokensService(AirwallexTransport transport) => _transport = transport;

    /// <summary>3|Update the Digital Wallet Token Status. Only available to platforms running their own white-labelled card program. Changes a digital wallet token's status - suspend, resume, delete, or activate via call centre verification (see <c>operation_type</c> below). Applied asynchronously: Airwallex accepts the request immediately, then confirms the status change with the card network. Airwallex performs cardholder ID&amp;V for call centre verification, before applying the change.</summary>
    public Task<AirwallexResponse> LifecycleAsync(string id, DigitalWalletTokensLifecycleRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.DigitalWalletTokensApi.Lifecycle(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|List all Digital Wallet Tokens. Get digital wallet tokens created under an account. Will default to a 30 day period unless both *to* and *from* created_at request fields are populated.</summary>
    public Task<AirwallexResponse<DigitalWalletTokensListResponse>> ListAsync(DigitalWalletTokensListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DigitalWalletTokensApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Digital Wallet Token. Retrieves details of a digital wallet token for a given token ID.</summary>
    public Task<AirwallexResponse<NonPciDigitalWalletToken>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DigitalWalletTokensApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
