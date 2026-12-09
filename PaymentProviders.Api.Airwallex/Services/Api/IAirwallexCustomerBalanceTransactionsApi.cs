using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexCustomerBalanceTransactionsApi
{
    [Get("/api/v1/pa/customer_balance_transactions/{id}")]
    Task<ApiResponse<CustomerBalanceTransactionResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
