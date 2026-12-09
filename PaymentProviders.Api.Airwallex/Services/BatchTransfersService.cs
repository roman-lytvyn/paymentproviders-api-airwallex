using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class BatchTransfersService
{
    private readonly AirwallexTransport _transport;

    internal BatchTransfersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>4|Add Items To a Batch. Add transfer items to a batch by specifying the batch transfer <c>id</c>. You may add 100 items at a time and add up to a maximum of 1000 items per batch transfer. Please note that you can only add items to a batch when its status is <c>DRAFTING</c>.</summary>
    public Task<AirwallexResponse<BatchTransfer>> AddItemsAsync(string id, BatchTransfersAddItemsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchTransfersApi.AddItems(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Batch Transfer. Create a new batch transfer.</summary>
    public Task<AirwallexResponse<BatchTransfer>> CreateAsync(BatchTransfersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchTransfersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Delete a Batch Transfer. Before submitting a batch transfer, you can delete a batch by specifying the batch transfer <c>id</c>. Please note that you can only delete a batch transfer when its status is <c>DRAFTING</c>.</summary>
    public Task<AirwallexResponse<BatchTransfer>> DeleteAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchTransfersApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|Delete Items Within a Batch. Before submitting a batch transfer, you can delete invalid or wrong items in the batch by specifying the batch transfer <c>id</c> and <c>item_ids</c>. Please note that you can only delete items when the batch transfer status is <c>DRAFTING</c>.</summary>
    public Task<AirwallexResponse<BatchTransfer>> DeleteItemsAsync(string id, BatchTransfersDeleteItemsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchTransfersApi.DeleteItems(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Batch Transfers. Retrieve batch transfers with optional filters on request id, status, or pagination parameters (page, page_size).</summary>
    public Task<AirwallexResponse<CursorBasedPagedQueryResultDtoOfBatchTransfer>> ListAsync(BatchTransfersListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchTransfersApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>9|List all Items Within a Batch. Retrieve all items added to the batch transfer by specifying the batch transfer <c>id</c>.</summary>
    public Task<AirwallexResponse<CursorBasedPagedQueryResultDtoOfBatchTransferItem>> ListItemsAsync(string id, BatchTransfersListItemsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchTransfersApi.ListItems(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Quote a Batch Transfer. After adding valid transfer items to the batch, you can quote/lock FX rates by specifying the batch transfer <c>id</c>. Please note that only valid items in the batch will be quoted; you can only quote a batch transfer when its status is <c>DRAFTING</c> or <c>IN_APPROVAL</c>.</summary>
    public Task<AirwallexResponse<BatchTransfer>> QuoteAsync(string id, BatchTransfersQuoteRequest? request = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchTransfersApi.Quote(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Batch Transfer. Retrieve details of a batch transfer by specifying the batch transfer <c>id</c>.</summary>
    public Task<AirwallexResponse<BatchTransfer>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchTransfersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Submit a Batch Transfer. Submit a batch transfer by specifying the batch transfer <c>id</c>. Please note that only valid items in the batch will be submitted. If no approval is required, this batch will transition to <c>SCHEDULED</c> status and will be processed by Airwallex accordingly. If approval is required, this batch will transition to <c>IN_APPROVAL</c> status.</summary>
    public Task<AirwallexResponse<BatchTransfer>> SubmitAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchTransfersApi.Submit(id, _transport.Headers(requestOptions), cancellationToken));
}
