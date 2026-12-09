using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPaymentConsentsApi
{
    [Post("/api/v1/pa/payment_consents/create")]
    Task<ApiResponse<PaymentConsent>> Create([Body] PaymentConsentsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_consents/{id}/disable")]
    Task<ApiResponse<PaymentConsent>> Disable(string id, [Body] PaymentConsentsDisableRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_consents")]
    Task<ApiResponse<PaymentConsentsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/payment_consents/{id}")]
    Task<ApiResponse<PaymentConsent>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_consents/{id}/update")]
    Task<ApiResponse<PaymentConsent>> Update(string id, [Body] PaymentConsentsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_consents/{id}/verify")]
    Task<ApiResponse<PaymentConsent>> Verify(string id, [Body] PaymentConsentsVerifyRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/payment_consents/{id}/verify_continue")]
    Task<ApiResponse<PaymentConsent>> VerifyContinue(string id, [Body] PaymentConsentsVerifyContinueRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
