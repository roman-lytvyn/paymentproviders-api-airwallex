using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPSPSettlementSplitsApi
{
    [Post("/api/v1/psp_settlement_splits/{id}/cancel")]
    Task<ApiResponse<SettlementSplit>> Cancel(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/psp_settlement_splits")]
    Task<ApiResponse<PSPSettlementSplitsListPspSettlementResponse>> ListPspSettlement([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/psp_settlement_splits/{id}/release")]
    Task<ApiResponse<SettlementSplit>> Release(string id, [Body] PSPSettlementSplitsReleaseRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/psp_settlement_splits/{id}")]
    Task<ApiResponse<SettlementSplit>> GetPspSettlement(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/psp_settlement_intents/{pspSettlementIntentId}/split")]
    Task<ApiResponse<CreateIntentSplit>> PspSettlementIntent(string pspSettlementIntentId, [Body] PSPSettlementSplitsPspSettlementIntentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
