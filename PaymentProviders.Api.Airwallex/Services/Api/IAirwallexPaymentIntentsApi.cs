using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPaymentIntentsApi
{
    [Post("/api/v1/pa/payment_intents/{id}/cancel")]
    Task<ApiResponse<PaymentIntentSingle>> Cancel(string id, [Body] PaymentIntentsCancelRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_intents/{id}/capture")]
    Task<ApiResponse<PaymentIntentSingle>> Capture(string id, [Body] PaymentIntentsCaptureRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_intents/{id}/confirm")]
    Task<ApiResponse<PaymentIntentSingle>> Confirm(string id, [Body] PaymentIntentsConfirmRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_intents/{id}/confirm_continue")]
    Task<ApiResponse<PaymentIntentSingle>> ConfirmContinue(string id, [Body] PaymentIntentsConfirmContinueRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_intents/create")]
    Task<ApiResponse<PaymentIntentSingle>> Create([Body] PaymentIntentsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_intents/{id}/increment_authorization")]
    Task<ApiResponse<PaymentIntentSingle>> IncrementAuthorization(string id, [Body] PaymentIntentsIncrementAuthorizationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_intents")]
    Task<ApiResponse<PaymentIntentsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_intents/{id}")]
    Task<ApiResponse<PaymentIntentSingle>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_intents/{id}/update")]
    Task<ApiResponse<PaymentIntentSingle>> Update(string id, [Body] PaymentIntentsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
