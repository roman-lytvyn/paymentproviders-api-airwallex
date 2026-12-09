using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexBatchTransfersApi
{
    [Post("/api/v1/batch_transfers/{id}/add_items")]
    Task<ApiResponse<BatchTransfer>> AddItems(string id, [Body] BatchTransfersAddItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/batch_transfers/create")]
    Task<ApiResponse<BatchTransfer>> Create([Body] BatchTransfersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/batch_transfers/{id}/delete")]
    Task<ApiResponse<BatchTransfer>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/batch_transfers/{id}/delete_items")]
    Task<ApiResponse<BatchTransfer>> DeleteItems(string id, [Body] BatchTransfersDeleteItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/batch_transfers")]
    Task<ApiResponse<CursorBasedPagedQueryResultDtoOfBatchTransfer>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/batch_transfers/{id}/items")]
    Task<ApiResponse<CursorBasedPagedQueryResultDtoOfBatchTransferItem>> ListItems(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/batch_transfers/{id}/quote")]
    Task<ApiResponse<BatchTransfer>> Quote(string id, [Body] BatchTransfersQuoteRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/batch_transfers/{id}")]
    Task<ApiResponse<BatchTransfer>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/batch_transfers/{id}/submit")]
    Task<ApiResponse<BatchTransfer>> Submit(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
