using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexRequestsForInformationApi
{
    [Get("/api/v1/rfis")]
    Task<ApiResponse<PagedRfiSessionQueryResult>> ListRfi([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/rfis/{id}/respond")]
    Task<ApiResponse<RfiSession>> Respond(string id, [Body] RequestsForInformationRespondRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/rfis/{id}")]
    Task<ApiResponse<RfiSession>> GetRfi(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
