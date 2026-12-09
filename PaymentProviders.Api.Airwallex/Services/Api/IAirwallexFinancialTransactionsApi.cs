using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexFinancialTransactionsApi
{
    [Get("/api/v1/financial_transactions")]
    Task<ApiResponse<FinancialTransactionsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/financial_transactions/{id}")]
    Task<ApiResponse<CoreBankingFinancialTransaction>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
