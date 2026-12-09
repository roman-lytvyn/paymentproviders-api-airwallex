using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class AccountCapabilitiesService
{
    private readonly AirwallexTransport _transport;

    internal AccountCapabilitiesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>3|Enable an Account Capability. Submit a request to enable a specific capability for your Airwallex account.</summary>
    public Task<AirwallexResponse<Response>> EnableAsync(string id, AccountCapabilitiesEnableRequest? request = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountCapabilitiesApi.Enable(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|List all Funding Limits. Before initiating a Direct Debit from a Linked Account or as a Funding Source, you may wish to query the available funding limit or Faster Direct Debit limit.</summary>
    public Task<AirwallexResponse<AccountCapabilitiesListFundingLimitsResponse>> ListFundingLimitsAsync(AccountCapabilitiesListFundingLimitsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountCapabilitiesApi.ListFundingLimits(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve an Account Capability. Get the status of a capability by providing the capability unique identifier.</summary>
    public Task<AirwallexResponse<Response>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountCapabilitiesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
