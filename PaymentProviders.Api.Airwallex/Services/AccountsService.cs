using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class AccountsService
{
    private readonly AirwallexTransport _transport;

    internal AccountsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>7|Agree To Terms and Conditions. Account agrees to terms and conditions.</summary>
    public Task<AirwallexResponse<Account>> AgreeTermsAndConditionsAsync(string id, AccountsAgreeTermsAndConditionsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.AgreeTermsAndConditions(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create an Account. Create a new Airwallex account for your users, merchants, subsidiaries, business partners or clients. You can append more information to the account after creation using the ‘update account’ endpoint. To append documents, please use the ‘file service’ endpoint. Once all the required information has been provided you can submit the account using the ‘Submit account for activation’ endpoint.</summary>
    public Task<AirwallexResponse<Account>> CreateAsync(AccountsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>10|Create an Account Amendment. Creates an amendment request to edit existing account data for an account that has passed KYC verification.</summary>
    public Task<AirwallexResponse<EmbeddedFinanceAmendment>> CreateAmendmentAsync(AccountsCreateAmendmentRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.CreateAmendment(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Retrieve Account Details. Retrieve account details for your own Airwallex account.</summary>
    public Task<AirwallexResponse<Account>> DetailAsync(AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.Detail(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|List all Connected Accounts. Get list of accounts connected to your platform. If you’re not a platform, the list is empty.</summary>
    public Task<AirwallexResponse<AccountsListResponse>> ListAsync(AccountsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>9|Reactivate an Account. Change an account status from SUSPENDED to ACTIVE, effectively reactivating it. This status change also applies to all accounts under the same client legal entity. If multiple accounts are affected, the response will include account information for all impacted accounts.</summary>
    public Task<AirwallexResponse<List<Account>>> ReactivateAsync(string id, AccountsReactivateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.Reactivate(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve an Account. Get a connected account by unique identifier.</summary>
    public Task<AirwallexResponse<Account>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>11|Retrieve an Account Amendment. Get an account amendment.</summary>
    public Task<AirwallexResponse<EmbeddedFinanceAmendment>> GetAmendmentAsync(string amendmentId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.GetAmendment(amendmentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>12|Retrieve Account Wallet Information. Retrieve your own account number and account name which other businesses on Airwallex can find you with.</summary>
    public Task<AirwallexResponse<AccountWalletInfo>> GetWalletInfoAsync(AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.GetWalletInfo(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Submit an Account for Activation. To complete registration of an Airwallex account, all mandatory fields and documentation must be submitted in line with the relevant business structure and jurisdiction. Please note that you must use the applicable tag that corresponds to documents uploaded as stated in the ‘Create an account’ section. After account activation, if you update <c>primary_contact.email</c> or <c>primary_contact.mobile</c> using the ‘Update account’ endpoint, you need to submit the account in order for the changes to take effect (available for individual accounts only).</summary>
    public Task<AirwallexResponse<Account>> SubmitAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.Submit(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|Suspend an Account. Change an account status from ACTIVE to SUSPENDED, effectively suspending it. This is a temporary status change that can be reversed with Reactivate. For official account closure, use Create an offboarding instead. This status change also applies to all accounts under the same client legal entity. If multiple accounts are affected, the response will include account information for all impacted accounts.</summary>
    public Task<AirwallexResponse<List<Account>>> SuspendAsync(string id, AccountsSuspendRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.Suspend(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Update a Connected Account. Once a new account is created and connected to yours, you can come back and update the account information following the instructions below. You can update this information prior to submitting the account for activation.</summary>
    public Task<AirwallexResponse<Account>> UpdateAsync(string id, AccountsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
