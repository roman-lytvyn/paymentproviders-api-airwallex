using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PlatformLiquidityProgramsService
{
    private readonly AirwallexTransport _transport;

    internal PlatformLiquidityProgramsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>4|Create a Program Spending Account. Creates a spending account for a program, allowing access to program funds when transacting.</summary>
    public Task<AirwallexResponse<CreateProgramSpendingAccountResponse>> CreateSpendingAccountAsync(string id, PlatformLiquidityProgramsCreateSpendingAccountRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformLiquidityProgramsApi.CreateSpendingAccount(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Deposit Funds Into a Program. Deposits funds into the program's settlement Airwallex account from the platform's wallet. The program limit balance will increase by the deposited amount.</summary>
    public Task<AirwallexResponse<PlatformLiquidityProgram>> DepositAsync(string id, PlatformLiquidityProgramsDepositRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformLiquidityProgramsApi.Deposit(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|List all Program Spending Accounts. Retrieve a list of spending accounts associated with a Platform Liquidity Program.</summary>
    public Task<AirwallexResponse<GetProgramSpendingAccounts>> ListSpendingAccountsAsync(string id, PlatformLiquidityProgramsListSpendingAccountsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformLiquidityProgramsApi.ListSpendingAccounts(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|List all Program Transactions. Retrieve a list of transactions that contributed to the balance in the Platform Liquidity Program.</summary>
    public Task<AirwallexResponse<GetProgramTransactions>> ListTransactionsAsync(string id, PlatformLiquidityProgramsListTransactionsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformLiquidityProgramsApi.ListTransactions(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Adjust Program Spending Account Limits. Updates a spending account's spending limits. Set <c>limit_policy</c> to <c>ENFORCED</c> to apply per-currency limits, or <c>BYPASSED</c> to turn them off. When enforcing, you can include <c>limit_adjustments</c> to raise or lower each currency's limit (a positive amount increases it, a negative amount decreases it). Leave <c>limit_adjustments</c> out when <c>limit_policy</c> is <c>BYPASSED</c>.</summary>
    public Task<AirwallexResponse<ProgramSpendingAccount>> SpendingAccountsAdjustLimitsAsync(string id, string spendingAccountId, PlatformLiquidityProgramsSpendingAccountsAdjustLimitsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformLiquidityProgramsApi.SpendingAccountsAdjustLimits(id, spendingAccountId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Program. Retrieve details of a Platform Liquidity Program.</summary>
    public Task<AirwallexResponse<PlatformLiquidityProgram>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformLiquidityProgramsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Retrieve a Program Spending Account. Retrieve details of a program spending account.</summary>
    public Task<AirwallexResponse<ProgramSpendingAccount>> GetSpendingAccountsAsync(string id, string spendingAccountId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformLiquidityProgramsApi.GetSpendingAccounts(id, spendingAccountId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Withdraw Funds From a Program. Withdraws funds from the program's settlement Airwallex account into the platform's wallet. The program limit balance will decrease by the withdrawn amount.</summary>
    public Task<AirwallexResponse<PlatformLiquidityProgram>> WithdrawAsync(string id, PlatformLiquidityProgramsWithdrawRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformLiquidityProgramsApi.Withdraw(id, request, _transport.Headers(requestOptions), cancellationToken));
}
