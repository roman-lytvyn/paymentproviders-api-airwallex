using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPurchaseOrdersApi
{
    [Post("/api/v1/spend/purchase_orders/create")]
    Task<ApiResponse<SpendPurchaseOrder>> Create([Body] PurchaseOrdersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/purchase_orders")]
    Task<ApiResponse<PurchaseOrderPagination>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/purchase_orders/{id}")]
    Task<ApiResponse<SpendPurchaseOrder>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/spend/purchase_orders/{id}/sync")]
    Task<ApiResponse<SpendPurchaseOrder>> Sync(string id, [Body] PurchaseOrdersSyncRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
