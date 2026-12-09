using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexExpensesApi
{
    [Get("/api/v1/spend/expenses")]
    Task<ApiResponse<ExpensePagination>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/expenses/{id}")]
    Task<ApiResponse<Expense>> GetExpense(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/spend/expenses/{id}/sync")]
    Task<ApiResponse<Expense>> Sync(string id, [Body] ExpensesSyncRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
