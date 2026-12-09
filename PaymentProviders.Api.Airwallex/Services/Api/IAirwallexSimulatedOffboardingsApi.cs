using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSimulatedOffboardingsApi
{
    [Post("/api/v1/simulation/accounts/{accountId}/offboardings/{id}/cancel")]
    Task<ApiResponse<SimulationSandboxOnlyOffboarding>> Cancel(string accountId, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/accounts/{accountId}/offboardings/{id}/complete")]
    Task<ApiResponse<SimulationSandboxOnlyOffboarding>> Complete(string accountId, string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
