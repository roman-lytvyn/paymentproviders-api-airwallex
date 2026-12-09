using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexMetersApi
{
    [Post("/api/v1/billing/meters/{id}/archive")]
    Task<ApiResponse<Meter>> Archive(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/meters/create")]
    Task<ApiResponse<Meter>> Create([Body] MetersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/meters")]
    Task<ApiResponse<CursorPaginationClientApiResponseMeter>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/meters/{id}/summaries")]
    Task<ApiResponse<CursorPaginationClientApiResponseMeterSummary>> ListSummaries(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/meters/{id}/restore")]
    Task<ApiResponse<Meter>> Restore(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/meters/{id}")]
    Task<ApiResponse<Meter>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/meters/{id}/update")]
    Task<ApiResponse<Meter>> Update(string id, [Body] MetersUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
