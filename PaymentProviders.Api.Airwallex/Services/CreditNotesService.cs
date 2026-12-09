using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class CreditNotesService
{
    private readonly AirwallexTransport _transport;

    internal CreditNotesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>9|Create Credit Note Line Items and Add Them to a Credit Note. Create Line Items and add them to a Credit Note. This is only possible when the Credit Note status is <c>DRAFT</c>. You can only add 100 line items at a time. The bulk create operation is atomic, all the line items created with the request will either succeed or fail together.</summary>
    public Task<AirwallexResponse<CreditNote>> AddLineItemsAsync(string id, CreditNotesAddLineItemsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.AddLineItems(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Credit Note. Create a Credit Note that is linked to an Invoice.</summary>
    public Task<AirwallexResponse<CreditNote>> CreateAsync(CreditNotesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Delete a Credit Note. Delete a draft Credit Note.</summary>
    public Task<AirwallexResponse<CreditNoteDeleted>> DeleteAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>13|Delete Credit Note Line Items From a Credit Note. Delete Line Items in a Credit Note. This is only possible when the Credit Note status is <c>DRAFT</c>. You can only delete 100 line items at a time. The bulk delete operation is atomic, all the removals in the request will either succeed or fail together.</summary>
    public Task<AirwallexResponse<CreditNote>> DeleteLineItemsAsync(string id, CreditNotesDeleteLineItemsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.DeleteLineItems(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Finalize a Credit Note. Finalize a draft Credit Note. If the type is <c>BEFORE_PAYMENT</c>, the <c>refund_amount</c> and <c>out_of_band_amount</c> must be null. If the type is <c>AFTER_PAYMENT</c>, you will need to allocate the <c>total_amount</c> of the credit note to either <c>refund_amount</c> or <c>out_of_band_amount</c>.</summary>
    public Task<AirwallexResponse<CreditNote>> FinalizeAsync(string id, CreditNotesFinalizeRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.Finalize(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Credit Notes. Retrieve a list of Credit Notes based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseCreditNote>> ListAsync(CreditNotesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>11|List all Credit Note Line Items. Retrieves a list of Credit Note Line Items based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseCreditNoteLineItem>> ListLineItemsAsync(string id, CreditNotesListLineItemsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.ListLineItems(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Preview a Credit Note. Preview a Credit Note that is linked to an Invoice.</summary>
    public Task<AirwallexResponse<CreditNotePreview>> PreviewAsync(CreditNotesPreviewRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.Preview(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Credit Note. Retrieves the details of a Credit Note.</summary>
    public Task<AirwallexResponse<CreditNote>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>10|Retrieve a Credit Note Line Item. Retrieves the details of a Credit Note Line Item.</summary>
    public Task<AirwallexResponse<CreditNoteLineItem>> GetLineItemAsync(string id, string lineItemId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.GetLineItem(id, lineItemId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Credit Note. Update a draft Credit Note.</summary>
    public Task<AirwallexResponse<CreditNote>> UpdateAsync(string id, CreditNotesUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>12|Update Credit Note Line Items in a Credit Note. Update Line Items in a Credit Note. This is only possible when the Credit Note status is <c>DRAFT</c>. You can only update 100 line items at a time. The bulk update operation is atomic, all the updates in the request will either succeed or fail together.</summary>
    public Task<AirwallexResponse<CreditNote>> UpdateLineItemsAsync(string id, CreditNotesUpdateLineItemsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.UpdateLineItems(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|Void a Credit Note. Void a finalized Credit Note. Transition from finalized to voided is allowed only when: 1) type of Credit Note is pre-payment 2) payment status of the linked Invoice is unpaid.</summary>
    public Task<AirwallexResponse<CreditNote>> VoidAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditNotesApi.Void(id, _transport.Headers(requestOptions), cancellationToken));
}
