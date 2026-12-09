using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class InvitationLinksService
{
    private readonly AirwallexTransport _transport;

    internal InvitationLinksService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create an Account Invitation Link.</summary>
    public Task<AirwallexResponse<AccountLink>> CreateAsync(InvitationLinksCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvitationLinksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve an Account Invitation Link.</summary>
    public Task<AirwallexResponse<AccountLink>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvitationLinksApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
