using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class HostedFlowsService
{
    private readonly AirwallexTransport _transport;

    internal HostedFlowsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>3|Authorize a Flow. Explicitly authorize the user to access a created hosted flow instance. You can then redirect the user to the <c>url</c> link in the response.</summary>
    public Task<AirwallexResponse<AuthorizedAWXHostedFlow>> AuthorizeAsync(string id, HostedFlowsAuthorizeRequest? request = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedFlowsApi.Authorize(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Flow. Create a hosted flow instance for an account. Specify the <c>account_id</c> of the connected account for which you are creating the flow, and the hosted flow <c>template</c> provided by Airwallex.</summary>
    public Task<AirwallexResponse<AWXHostedFlow>> CreateAsync(HostedFlowsCreateRequest? request = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedFlowsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Flow. Get the AWX Hosted Flow instance by its unique identifier.</summary>
    public Task<AirwallexResponse<AWXHostedFlow>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedFlowsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
