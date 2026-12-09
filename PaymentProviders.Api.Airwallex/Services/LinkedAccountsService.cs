using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class LinkedAccountsService
{
    private readonly AirwallexTransport _transport;

    internal LinkedAccountsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>4|Generate a Linked Account Authentication. Generates a Linked Account authentication. You will retrieve an authentication token with the specified Open Banking provider to verify the ownership of the external bank account, so that the external bank account owner may verify their access to the account.</summary>
    public Task<AirwallexResponse<LinkedAccountAuth>> AuthAsync(LinkedAccountsAuthRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.Auth(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>10|Complete the Authentication Refresh. Completes the authentication refresh. After the refresh authentication process is confirmed, the corresponding Linked Account status will become <c>SUCCEEDED</c>.</summary>
    public Task<AirwallexResponse<bool>> CompleteAuthAsync(string id, LinkedAccountsCompleteAuthRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.CompleteAuth(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>9|Confirm a Linked Account Among Candidate Accounts. Confirm your Linked Account among a list of candidate accounts that have already been verified.</summary>
    public Task<AirwallexResponse<Dictionary<string, dynamic>>> ConfirmAsync(string id, LinkedAccountsConfirmRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.Confirm(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Linked Account. Links an external bank account to your Airwallex account. If you would like to use Open Banking as your verification method, please first call on the <c>linked_accounts/auth</c> endpoint to generate an authentication token.</summary>
    public Task<AirwallexResponse<LinkedAccount>> CreateAsync(LinkedAccountsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Linked Accounts. Returns a list of Linked Accounts associated with a specific Airwallex account.</summary>
    public Task<AirwallexResponse<LinkedAccountsListResponse>> ListAsync(LinkedAccountsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Check Available Balances. Retrieves the balance of a Linked Account using the given Linked Account unique identifier. This API is only available to Linked Accounts where <c>capabilities.balance_check</c> is true. The request will be routed to the respective financial institutions, so you may experience a slight delay in the response.</summary>
    public Task<AirwallexResponse<LinkedAccountsListBalancesResponse>> ListBalancesAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.ListBalances(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Refresh a Linked Account Authentication. Refreshes a Linked Account authentication after it has expired. You can call <c>/complete_auth</c> in onSuccess callback from the Open Banking provider to inform Airwallex it has been completed. Otherwise, the Linked Account status will remain as <c>REQUIRES_ACTION</c>.</summary>
    public Task<AirwallexResponse<LinkedAccountAuth>> RefreshAsync(string id, LinkedAccountsRefreshRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.Refresh(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Linked Account. Retrieves details of a Linked Account using the given Linked Account unique identifier.</summary>
    public Task<AirwallexResponse<LinkedAccount>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>11|Retrieve a Direct Debit Deposit Mandate. Retrieves the mandate of a Linked Account using the given Linked Account unique identifier.</summary>
    public Task<AirwallexResponse<CoreResourcesMandate>> GetMandateAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.GetMandate(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>12|Update a Direct Debit Deposit Mandate. Adds a mandate to the Linked Account, if it was not provided at the time of creation, or renews an existing mandate. The external bank account owner must sign and agree to the mandate to enable Direct Debits.</summary>
    public Task<AirwallexResponse<CoreResourcesMandate>> UpdateMandateAsync(string id, LinkedAccountsUpdateMandateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.UpdateMandate(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|Suspend a Linked Account. Suspend the link between your external bank account and your Airwallex account. This will also revoke any mandate objects attached to your Linked Account. To reverse this action, you will have to create a new Linked Account and go through verification.</summary>
    public Task<AirwallexResponse<bool>> SuspendAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.Suspend(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Verify Linked Account with Micro-deposits. Verifies your Linked Account using the micro-deposit amounts received in the Linked Account.</summary>
    public Task<AirwallexResponse<LinkedAccount>> VerifyMicrodepositsAsync(string id, LinkedAccountsVerifyMicrodepositsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinkedAccountsApi.VerifyMicrodeposits(id, request, _transport.Headers(requestOptions), cancellationToken));
}
