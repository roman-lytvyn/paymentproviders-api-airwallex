using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexCreditNotesApi
{
    [Post("/api/v1/billing/credit_notes/{id}/add_line_items")]
    Task<ApiResponse<CreditNote>> AddLineItems(string id, [Body] CreditNotesAddLineItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/credit_notes/create")]
    Task<ApiResponse<CreditNote>> Create([Body] CreditNotesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/credit_notes/{id}/delete")]
    Task<ApiResponse<CreditNoteDeleted>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/credit_notes/{id}/delete_line_items")]
    Task<ApiResponse<CreditNote>> DeleteLineItems(string id, [Body] CreditNotesDeleteLineItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/credit_notes/{id}/finalize")]
    Task<ApiResponse<CreditNote>> Finalize(string id, [Body] CreditNotesFinalizeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/credit_notes")]
    Task<ApiResponse<CursorPaginationClientApiResponseCreditNote>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/credit_notes/{id}/line_items")]
    Task<ApiResponse<CursorPaginationClientApiResponseCreditNoteLineItem>> ListLineItems(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/credit_notes/preview")]
    Task<ApiResponse<CreditNotePreview>> Preview([Body] CreditNotesPreviewRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/credit_notes/{id}")]
    Task<ApiResponse<CreditNote>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/credit_notes/{id}/line_items/{lineItemId}")]
    Task<ApiResponse<CreditNoteLineItem>> GetLineItem(string id, string lineItemId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/credit_notes/{id}/update")]
    Task<ApiResponse<CreditNote>> Update(string id, [Body] CreditNotesUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/credit_notes/{id}/update_line_items")]
    Task<ApiResponse<CreditNote>> UpdateLineItems(string id, [Body] CreditNotesUpdateLineItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/credit_notes/{id}/void")]
    Task<ApiResponse<CreditNote>> Void(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
