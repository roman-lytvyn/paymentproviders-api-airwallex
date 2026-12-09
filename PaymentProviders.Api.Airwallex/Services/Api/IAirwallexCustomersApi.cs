using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexCustomersApi
{
    [Post("/api/v1/pa/customers/create")]
    Task<ApiResponse<Customer>> Create([Body] CustomersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/customers/{id}/generate_client_secret")]
    Task<ApiResponse<CustomerClientSecret>> GenerateClientSecret(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/customers")]
    Task<ApiResponse<CustomersListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/customers/{id}")]
    Task<ApiResponse<Customer>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/customers/{id}/update")]
    Task<ApiResponse<Customer>> Update(string id, [Body] CustomersUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
