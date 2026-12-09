using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSimulatedIssuingApi
{
    [Post("/api/v1/simulation/issuing/card_transaction_lifecycles/{cardTransactionLifecycleId}/capture")]
    Task<ApiResponse<SimulationTransaction>> CaptureTransaction(string cardTransactionLifecycleId, [Body] SimulatedIssuingCaptureTransactionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/issuing/create")]
    Task<ApiResponse<SimulationTransaction>> Create([Body] SimulatedIssuingCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/issuing/threeds/notify")]
    Task<ApiResponse<SimulationThreedsNotification>> NotifyThreeds([Body] SimulatedIssuingNotifyThreedsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/issuing/cardholders/{id}/pass_review")]
    Task<ApiResponse<bool>> PassReviewCardholder(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/issuing/refund")]
    Task<ApiResponse<SimulationTransaction>> Refund([Body] SimulatedIssuingRefundRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/issuing/card_transaction_lifecycles/{cardTransactionLifecycleId}/reverse")]
    Task<ApiResponse<SimulationTransaction>> ReverseTransaction(string cardTransactionLifecycleId, [Body] SimulatedIssuingReverseTransactionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
