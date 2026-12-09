using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPSPSettlementIntentsApi
{
    [Post("/api/v1/psp_settlement_intents/{id}/cancel")]
    Task<ApiResponse<SettlementIntent>> Cancel(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/psp_settlement_intents/create")]
    Task<ApiResponse<SettlementIntent>> CreatePspSettlement([Body] PSPSettlementIntentsCreatePspSettlementRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/psp_settlement_intents")]
    Task<ApiResponse<PSPSettlementIntentsListPspSettlementResponse>> ListPspSettlement([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/psp_settlement_intents/{id}")]
    Task<ApiResponse<SettlementIntent>> GetPspSettlement(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/psp_settlement_intents/{id}/submit")]
    Task<ApiResponse<SettlementIntent>> Submit(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/psp_settlement_intents/{id}/update")]
    Task<ApiResponse<SettlementIntent>> UpdatePspSettlement(string id, [Body] PSPSettlementIntentsUpdatePspSettlementRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
