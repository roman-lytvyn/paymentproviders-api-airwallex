using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPayersApi
{
    [Post("/api/v1/payers/create")]
    Task<ApiResponse<PayerContact>> Create([Body] PayersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/payers/{id}/delete")]
    Task<ApiResponse<bool>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/payers")]
    Task<ApiResponse<PayersListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/payers/{id}")]
    Task<ApiResponse<PayerContact>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/payers/schema")]
    Task<ApiResponse<SchemaResult>> Schema([Body] PayersSchemaRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/payers/{id}/update")]
    Task<ApiResponse<PayerContact>> Update(string id, [Body] PayersUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/payers/validate")]
    Task<ApiResponse<Dictionary<string, dynamic>>> Validate([Body] PayersValidateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
