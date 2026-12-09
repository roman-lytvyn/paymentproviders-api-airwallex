using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSimulatedTransfersApi
{
    [Post("/api/v1/simulation/transfers/{id}/transition")]
    Task<ApiResponse<SimulationTransfer>> Transition(string id, [Body] SimulatedTransfersTransitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
