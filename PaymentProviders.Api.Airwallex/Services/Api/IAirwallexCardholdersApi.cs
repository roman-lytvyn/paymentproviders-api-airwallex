using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexCardholdersApi
{
    [Post("/api/v1/issuing/cardholders/create")]
    Task<ApiResponse<NonPciCardholder>> Create([Body] CardholdersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/issuing/cardholders/{id}/delete")]
    Task<ApiResponse<NonPciDeleteCardholder>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/cardholders")]
    Task<ApiResponse<CardholdersListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/cardholders/{id}")]
    Task<ApiResponse<NonPciCardholder>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/issuing/cardholders/{id}/update")]
    Task<ApiResponse<NonPciCardholder>> Update(string id, [Body] CardholdersUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
