using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPlatformLiquidityProgramsApi
{
    [Post("/api/v1/platform_liquidity_programs/{id}/program_spending_accounts/create")]
    Task<ApiResponse<CreateProgramSpendingAccountResponse>> CreateSpendingAccount(string id, [Body] PlatformLiquidityProgramsCreateSpendingAccountRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/platform_liquidity_programs/{id}/deposit")]
    Task<ApiResponse<PlatformLiquidityProgram>> Deposit(string id, [Body] PlatformLiquidityProgramsDepositRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/platform_liquidity_programs/{id}/program_spending_accounts")]
    Task<ApiResponse<GetProgramSpendingAccounts>> ListSpendingAccounts(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/platform_liquidity_programs/{id}/transactions")]
    Task<ApiResponse<GetProgramTransactions>> ListTransactions(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/platform_liquidity_programs/{id}/program_spending_accounts/{spendingAccountId}/adjust_limits")]
    Task<ApiResponse<ProgramSpendingAccount>> SpendingAccountsAdjustLimits(string id, string spendingAccountId, [Body] PlatformLiquidityProgramsSpendingAccountsAdjustLimitsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/platform_liquidity_programs/{id}")]
    Task<ApiResponse<PlatformLiquidityProgram>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/platform_liquidity_programs/{id}/program_spending_accounts/{spendingAccountId}")]
    Task<ApiResponse<ProgramSpendingAccount>> GetSpendingAccounts(string id, string spendingAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/platform_liquidity_programs/{id}/withdraw")]
    Task<ApiResponse<PlatformLiquidityProgram>> Withdraw(string id, [Body] PlatformLiquidityProgramsWithdrawRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
