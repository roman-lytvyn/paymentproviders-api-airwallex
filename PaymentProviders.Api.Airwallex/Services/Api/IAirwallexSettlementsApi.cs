using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSettlementsApi
{
    [Get("/api/v1/pa/financial/settlements")]
    Task<ApiResponse<SettlementsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/financial/settlements/{id}/report")]
    Task<ApiResponse<PaymentAcceptanceFinancialSettlementReport>> ListReport(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/financial/settlements/{id}")]
    Task<ApiResponse<PaymentAcceptanceFinancialSettlement>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
