using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexBillsApi
{
    [Post("/api/v1/spend/bills/create")]
    Task<ApiResponse<Bill>> Create([Body] BillsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/bills")]
    Task<ApiResponse<BillPagination>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/spend/bills/{id}/mark_as_paid")]
    Task<ApiResponse<Bill>> MarkAsPaid(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/bills/{id}")]
    Task<ApiResponse<Bill>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/spend/bills/{id}/sync")]
    Task<ApiResponse<Bill>> Sync(string id, [Body] BillsSyncRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
