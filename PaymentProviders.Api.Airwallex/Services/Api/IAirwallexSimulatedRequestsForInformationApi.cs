using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSimulatedRequestsForInformationApi
{
    [Post("/api/v1/simulation/rfis/{id}/close")]
    Task<ApiResponse<SimulationRfiSession>> Close(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/rfis/create")]
    Task<ApiResponse<SimulationRfiSession>> CreateRfi([Body] SimulatedRequestsForInformationCreateRfiRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/rfis/{id}/follow_up")]
    Task<ApiResponse<SimulationRfiSession>> Followup(string id, [Body] SimulatedRequestsForInformationFollowupRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
