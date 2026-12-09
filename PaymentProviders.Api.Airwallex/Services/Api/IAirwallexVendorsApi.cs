using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexVendorsApi
{
    [Post("/api/v1/spend/vendors/create")]
    Task<ApiResponse<Vendor>> Create([Body] VendorsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/vendors")]
    Task<ApiResponse<VendorPagination>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/vendors/{id}")]
    Task<ApiResponse<Vendor>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/spend/vendors/{id}/sync")]
    Task<ApiResponse<Vendor>> Sync(string id, [Body] VendorsSyncRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
