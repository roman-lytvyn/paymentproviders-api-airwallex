using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPaymentDisputesApi
{
    [Post("/api/v1/pa/payment_disputes/{id}/accept")]
    Task<ApiResponse<PaymentDispute>> Accept(string id, [Body] PaymentDisputesAcceptRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_disputes/{id}/challenge")]
    Task<ApiResponse<PaymentDispute>> Challenge(string id, [Body] PaymentDisputesChallengeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_disputes")]
    Task<ApiResponse<PageResponseDTOOfPaymentAcceptancePaymentDispute>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_disputes/{id}/related_payment_intents")]
    Task<ApiResponse<PageResponseDTOOfPaymentAcceptanceRelatedOrder>> ListRelatedIntents(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_disputes/{id}")]
    Task<ApiResponse<PaymentDispute>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_disputes/{id}/update")]
    Task<ApiResponse<PaymentDispute>> Update(string id, [Body] PaymentDisputesUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
