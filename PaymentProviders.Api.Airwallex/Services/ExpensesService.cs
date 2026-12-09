using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ExpensesService
{
    private readonly AirwallexTransport _transport;

    internal ExpensesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all Expenses. List expenses based on the query parameters.</summary>
    public Task<AirwallexResponse<ExpensePagination>> ListAsync(ExpensesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExpensesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve an Expense. Retrieves the details of an existing expense.</summary>
    public Task<AirwallexResponse<Expense>> GetExpenseAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExpensesApi.GetExpense(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Update Expense Sync Status. Updates the sync status of an existing expense. A sync status can only move in the following directions: * <c>NOT_SYNCED</c> can move to <c>READY_TO_SYNC</c>, <c>SYNC_FAILED</c>, or <c>SYNCED</c>. * <c>READY_TO_SYNC</c> can move to <c>SYNCED</c> or <c>SYNC_FAILED</c>. * <c>SYNC_FAILED</c> can move to <c>SYNCED</c> or <c>READY_TO_SYNC</c>. * <c>SYNCED</c> is a final state and cannot move to any other status. <c>NOT_SYNCED</c> is the initial status of an expense and cannot be set through this endpoint.</summary>
    public Task<AirwallexResponse<Expense>> SyncAsync(string id, ExpensesSyncRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExpensesApi.Sync(id, request, _transport.Headers(requestOptions), cancellationToken));
}
