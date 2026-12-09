using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexTerminalsApi
{
    [Post("/api/v1/pa/pos/terminals/{id}/activate")]
    Task<ApiResponse<Terminal>> Activate(string id, [Body] TerminalsActivateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/pos/terminals/{id}/cancel_current_operation")]
    Task<ApiResponse<Terminal>> CancelCurrentOperation(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/pos/terminals/create")]
    Task<ApiResponse<Terminal>> Create([Body] TerminalsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/pos/terminals/{id}/deactivate")]
    Task<ApiResponse<Terminal>> Deactivate(string id, [Body] TerminalsDeactivateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/pos/terminals")]
    Task<ApiResponse<ListOfTerminal>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/pos/terminals/{id}/process_payment_intent")]
    Task<ApiResponse<Terminal>> ProcessPaymentIntent(string id, [Body] TerminalsProcessPaymentIntentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/pos/terminals/{id}/reset_password")]
    Task<ApiResponse<Terminal>> ResetPassword(string id, [Body] TerminalsResetPasswordRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/pos/terminals/{id}")]
    Task<ApiResponse<Terminal>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/pos/terminals/{id}/terminate")]
    Task<ApiResponse<Terminal>> Terminate(string id, [Body] TerminalsTerminateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/pos/terminals/{id}/update")]
    Task<ApiResponse<Terminal>> Update(string id, [Body] TerminalsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
