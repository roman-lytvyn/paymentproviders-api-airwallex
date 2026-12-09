using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class InvoicesService
{
    private readonly AirwallexTransport _transport;

    internal InvoicesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>11|Create Invoice Line Items and Add Them to an Invoice. This is only possible when the status of an Invoice is in <c>DRAFT</c>. You can add up to 100 line items at a time. This bulk operation is atomic.</summary>
    public Task<AirwallexResponse<Invoice>> AddLineItemsAsync(string id, InvoicesAddLineItemsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.AddLineItems(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create an Invoice. Creates a one-off Invoice.</summary>
    public Task<AirwallexResponse<Invoice>> CreateAsync(InvoicesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>9|Delete a Draft Invoice. Delete a draft Invoice.</summary>
    public Task<AirwallexResponse<InvoiceDeleted>> DeleteAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>15|Delete Invoice Line Items Within an Invoice. This is only possible when the status of an Invoice is in <c>DRAFT</c>. You can delete up to 100 line items at a time. This bulk operation is atomic.</summary>
    public Task<AirwallexResponse<Invoice>> DeleteLineItemsAsync(string id, InvoicesDeleteLineItemsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.DeleteLineItems(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Finalize an Invoice. Finalizes a draft invoice.</summary>
    public Task<AirwallexResponse<Invoice>> FinalizeAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Finalize(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Invoices. Retrieves a list of Invoices based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseInvoice>> ListAsync(InvoicesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>17|List all Invoice Line Item Groups. Retrieves a list of line item groups for an Invoice.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseLineItemGroup>> ListLineItemGroupsAsync(string id, InvoicesListLineItemGroupsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.ListLineItemGroups(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>13|List all Invoice Line Items. Retrieves a list of Invoice Line Items based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseInvoiceItem>> ListLineItemsAsync(string id, InvoicesListLineItemsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.ListLineItems(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Mark an Invoice As Paid. Mark a finalized Invoice that has already been paid out-of-band.</summary>
    public Task<AirwallexResponse<Invoice>> MarkAsPaidAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.MarkAsPaid(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|Pay an Invoice. Pay a finalized <c>AUTO_CHARGE</c> Invoice using an existing Payment Source.</summary>
    public Task<AirwallexResponse<Invoice>> PayAsync(string id, InvoicesPayRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Pay(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Preview an Invoice. Preview the upcoming invoice of an existing Subscription, including proposed updates when update parameters are provided, or the first invoice of a new subscription when <c>subscription_id</c> is omitted. Omitted update fields remain unchanged. No changes are applied or payments collected.</summary>
    public Task<AirwallexResponse<InvoicePreview>> PreviewAsync(InvoicesPreviewRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Preview(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve an Invoice. Retrieves the details of an Invoice.</summary>
    public Task<AirwallexResponse<Invoice>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>12|Retrieve an Invoice Line Item. Retrieves the details of a line item on an Invoice.</summary>
    public Task<AirwallexResponse<InvoiceItem>> GetLineItemAsync(string id, string itemId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.GetLineItem(id, itemId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>16|Retrieve an Invoice Line Item Group. Retrieves the details of a line item group on an Invoice.</summary>
    public Task<AirwallexResponse<LineItemGroup>> GetLineItemGroupsAsync(string id, string groupId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.GetLineItemGroups(id, groupId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update an Invoice. Updates a draft Invoice. Only fields provided in the request are updated, while omitted fields remain unchanged. Array fields are fully replaced if included. Set a field to null or an empty string (for strings) to clear its value.</summary>
    public Task<AirwallexResponse<Invoice>> UpdateAsync(string id, InvoicesUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>14|Update Invoice Line Items in an Invoice. This is only possible when the status of an Invoice is in <c>DRAFT</c>. You can update up to 100 line items at a time. This bulk operation is atomic.</summary>
    public Task<AirwallexResponse<Invoice>> UpdateLineItemsAsync(string id, InvoicesUpdateLineItemsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.UpdateLineItems(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>10|Void an Invoice. Void a finalized Invoice.</summary>
    public Task<AirwallexResponse<Invoice>> VoidAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Void(id, _transport.Headers(requestOptions), cancellationToken));
}
