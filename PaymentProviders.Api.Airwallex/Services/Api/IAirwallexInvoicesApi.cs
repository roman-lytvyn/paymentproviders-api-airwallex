using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexInvoicesApi
{
    [Post("/api/v1/billing/invoices/{id}/add_line_items")]
    Task<ApiResponse<Invoice>> AddLineItems(string id, [Body] InvoicesAddLineItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/invoices/create")]
    Task<ApiResponse<Invoice>> Create([Body] InvoicesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/invoices/{id}/delete")]
    Task<ApiResponse<InvoiceDeleted>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/invoices/{id}/delete_line_items")]
    Task<ApiResponse<Invoice>> DeleteLineItems(string id, [Body] InvoicesDeleteLineItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/invoices/{id}/finalize")]
    Task<ApiResponse<Invoice>> Finalize(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/invoices")]
    Task<ApiResponse<CursorPaginationClientApiResponseInvoice>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/invoices/{id}/line_item_groups")]
    Task<ApiResponse<CursorPaginationClientApiResponseLineItemGroup>> ListLineItemGroups(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/invoices/{id}/line_items")]
    Task<ApiResponse<CursorPaginationClientApiResponseInvoiceItem>> ListLineItems(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/invoices/{id}/mark_as_paid")]
    Task<ApiResponse<Invoice>> MarkAsPaid(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/invoices/{id}/pay")]
    Task<ApiResponse<Invoice>> Pay(string id, [Body] InvoicesPayRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/invoices/preview")]
    Task<ApiResponse<InvoicePreview>> Preview([Body] InvoicesPreviewRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/invoices/{id}")]
    Task<ApiResponse<Invoice>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/invoices/{id}/line_items/{itemId}")]
    Task<ApiResponse<InvoiceItem>> GetLineItem(string id, string itemId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/invoices/{id}/line_item_groups/{groupId}")]
    Task<ApiResponse<LineItemGroup>> GetLineItemGroups(string id, string groupId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/invoices/{id}/update")]
    Task<ApiResponse<Invoice>> Update(string id, [Body] InvoicesUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/invoices/{id}/update_line_items")]
    Task<ApiResponse<Invoice>> UpdateLineItems(string id, [Body] InvoicesUpdateLineItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/invoices/{id}/void")]
    Task<ApiResponse<Invoice>> Void(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
