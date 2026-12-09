using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class GlobalAccountsService
{
    private readonly AirwallexTransport _transport;

    internal GlobalAccountsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>9|List all Aliases. Retrieves a list of aliases registered to a given Global Account.</summary>
    public Task<AirwallexResponse<PagedGlobalAccountAliasClient>> ListAliasesAsync(string globalAccountId, GlobalAccountsListAliasesOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.ListAliases(globalAccountId, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>13|Cancel an Alias for a Global Account. Cancels an alias for a Global Account. Once cancelled, the alias can no longer be used for any transactions, such as receiving funds.</summary>
    public Task<AirwallexResponse<GlobalAccountAliasClient>> AliasesCancelAsync(string globalAccountId, string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.AliasesCancel(globalAccountId, id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Close a Global Account. Close a global account created under your Airwallex account.</summary>
    public Task<AirwallexResponse<GlobalAccountClient>> CloseAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.Close(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Global Account. Submit a request to create a new global account in your chosen currency. This global account can be used for the purpose of receiving funds from your payers via the local clearing system or swift system.</summary>
    public Task<AirwallexResponse<ActiveGlobalAccount>> CreateAsync(GlobalAccountsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Create an Alias for a Global Account. Creates an alias for a Global Account to receive funds. Supported alias types include: <c>EMAIL</c>, <c>PHONE_NUMBER</c>, and <c>AUSTRALIAN_BUSINESS_NUMBER</c>. For alias types <c>EMAIL</c> or <c>PHONE_NUMBER</c>, a verification code will be sent via email or SMS respectively. You must submit this code for verification using the Submit Alias verification code endpoint to complete the alias creation process.</summary>
    public Task<AirwallexResponse<GlobalAccountAliasClient>> AliasesCreateAsync(string globalAccountId, GlobalAccountsAliasesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.AliasesCreate(globalAccountId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Generate Global Account Statement. Generate global account statement letter, return as file stream.</summary>
    public Task<AirwallexResponse<string>> GenerateStatementLetterAsync(string id, GlobalAccountsGenerateStatementLetterRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.GenerateStatementLetter(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>10|Initiate an Alias Port for a Global Account. Initiates an alias port to transfer the alias details to a different Airwallex Global Account or to another external bank account. After you submit the request, the alias status changes to PORT_INITIATED and then requires further action to complete the port once the alias becomes portable. To complete the port, register the alias details to another Airwallex Global Account using Create an Alias for a Global Account or with another external bank account provider.</summary>
    public Task<AirwallexResponse<GlobalAccountAliasClient>> AliasesInitiatePortAsync(string globalAccountId, string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.AliasesInitiatePort(globalAccountId, id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Global Accounts. Get list of global accounts created by your Airwallex account.</summary>
    public Task<AirwallexResponse<PagedGlobalAccount>> ListAsync(GlobalAccountsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>15|List all Direct Debit Payout Mandates. Get a list of Direct Debit Payout Mandates by an Airwallex global account id.</summary>
    public Task<AirwallexResponse<GlobalAccountsListMandatesResponse>> ListMandatesAsync(string globalAccountId, GlobalAccountsListMandatesOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.ListMandates(globalAccountId, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>17|List all Global Account Transactions. Obtain transaction details of funds received into your specified global account.</summary>
    public Task<AirwallexResponse<GlobalAccountsListTransactionsResponse>> ListTransactionsAsync(string id, GlobalAccountsListTransactionsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.ListTransactions(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>16|Cancel a Direct Debit Payout Mandate. Cancel a Direct Debit Payout Mandate by an Airwallex global account id and mandate id.</summary>
    public Task<AirwallexResponse<bool>> MandatesCancelAsync(string globalAccountId, string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.MandatesCancel(globalAccountId, id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>12|Request New Alias Verification Code. Requests new verification code for an alias to complete the alias creation process.</summary>
    public Task<AirwallexResponse<GlobalAccountAliasClient>> AliasesRequestNewVerificationCodeAsync(string globalAccountId, string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.AliasesRequestNewVerificationCode(globalAccountId, id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Global Account. Get global account by an Airwallex global account id.</summary>
    public Task<AirwallexResponse<GlobalAccountClient>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|Retrieve an Alias. Retrieves details of an alias using the given alias ID.</summary>
    public Task<AirwallexResponse<GlobalAccountAliasClient>> GetAliasesAsync(string globalAccountId, string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.GetAliases(globalAccountId, id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>14|Retrieve a Direct Debit Payout Mandate. Get a Direct Debit Payout Mandate by an Airwallex global account id and mandate id.</summary>
    public Task<AirwallexResponse<DirectDebitOutMandate>> GetMandateAsync(string globalAccountId, string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.GetMandate(globalAccountId, id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>11|Submit Alias Verification Code. Submits the verification code (received via email or SMS) to complete the alias creation process. If the code has expired or the verification attempt limit is reached, request a new verification code using the Request new Alias verification code endpoint.</summary>
    public Task<AirwallexResponse<GlobalAccountAliasClient>> AliasesSubmitVerificationCodeAsync(string globalAccountId, string id, GlobalAccountsAliasesSubmitVerificationCodeRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.AliasesSubmitVerificationCode(globalAccountId, id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update an Existing Global Account. Edit an existing global account nick_name, deposit_conversion_currency or alternate_account_identifiers stored on the Airwallex platform.</summary>
    public Task<AirwallexResponse<GlobalAccountClient>> UpdateAsync(string id, GlobalAccountsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GlobalAccountsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
