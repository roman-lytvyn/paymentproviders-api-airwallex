using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class TerminalsService
{
    private readonly AirwallexTransport _transport;

    internal TerminalsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>5|Activate a Terminal. Activate a Terminal.</summary>
    public Task<AirwallexResponse<Terminal>> ActivateAsync(string id, TerminalsActivateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Activate(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>10|Cancel Current Operation on a Terminal. Cancel current operation on a Terminal if possible.</summary>
    public Task<AirwallexResponse<Terminal>> CancelCurrentOperationAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.CancelCurrentOperation(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Terminal. Create a new Terminal. The <c>activation_code</c> must be provided in the request body. The <c>nickname</c> is optional and can be used to identify the terminal.</summary>
    public Task<AirwallexResponse<Terminal>> CreateAsync(TerminalsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|Deactivate a Terminal. Deactivate a Terminal.</summary>
    public Task<AirwallexResponse<Terminal>> DeactivateAsync(string id, TerminalsDeactivateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Deactivate(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Terminals. List all Terminals.</summary>
    public Task<AirwallexResponse<ListOfTerminal>> ListAsync(TerminalsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Process a Payment Intent in a Terminal. Process a Payment Intent In a Terminal.</summary>
    public Task<AirwallexResponse<Terminal>> ProcessPaymentIntentAsync(string id, TerminalsProcessPaymentIntentRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.ProcessPaymentIntent(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Reset a Terminal Password. Reset a Terminal password.</summary>
    public Task<AirwallexResponse<Terminal>> ResetPasswordAsync(string id, TerminalsResetPasswordRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.ResetPassword(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Terminal. Retrieve a Terminal by unique identifier.</summary>
    public Task<AirwallexResponse<Terminal>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>9|Terminate a Terminal. Terminate a Terminal.</summary>
    public Task<AirwallexResponse<Terminal>> TerminateAsync(string id, TerminalsTerminateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Terminate(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Terminal. Update a Terminal.</summary>
    public Task<AirwallexResponse<Terminal>> UpdateAsync(string id, TerminalsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
