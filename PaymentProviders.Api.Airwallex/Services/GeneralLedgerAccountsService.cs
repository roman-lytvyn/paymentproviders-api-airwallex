using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class GeneralLedgerAccountsService
{
    private readonly AirwallexTransport _transport;

    internal GeneralLedgerAccountsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a General Ledger Account. Creates a new General Ledger (GL) account for coding Airwallex Spend transactions.</summary>
    public Task<AirwallexResponse<GLAccount>> CreateGLAccountAsync(GeneralLedgerAccountsCreateGLAccountRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GeneralLedgerAccountsApi.CreateGLAccount(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all General Ledger Accounts. Returns General Ledger (GL) accounts used in Airwallex Spend, filtered by the specified query parameters.</summary>
    public Task<AirwallexResponse<GLAccountPagination>> ListGLAccountsAsync(GeneralLedgerAccountsListGLAccountsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GeneralLedgerAccountsApi.ListGLAccounts(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a General Ledger Account. Retrieves an existing General Ledger (GL) account used in Airwallex Spend.</summary>
    public Task<AirwallexResponse<GLAccount>> GetGLAccountAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GeneralLedgerAccountsApi.GetGLAccount(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a General Ledger Account. Updates an existing General Ledger (GL) account used in Airwallex Spend.</summary>
    public Task<AirwallexResponse<GLAccount>> UpdateGLAccountAsync(string id, GeneralLedgerAccountsUpdateGLAccountRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GeneralLedgerAccountsApi.UpdateGLAccount(id, request, _transport.Headers(requestOptions), cancellationToken));
}
