using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexFinancialReportsApi
{
    [Post("/api/v1/finance/financial_reports/create")]
    Task<ApiResponse<CoreBankingFinancialReportRes>> Create([Body] FinancialReportsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/finance/financial_reports")]
    Task<ApiResponse<FinancialReportsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/finance/financial_reports/{id}/content")]
    Task<ApiResponse<HttpContent>> ListContent(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/finance/financial_reports/{id}")]
    Task<ApiResponse<CoreBankingFinancialReportRes>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
