using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSimulatedDepositsApi
{
    [Post("/api/v1/simulation/deposit/create")]
    Task<ApiResponse<SimulationGaDeposit>> Create([Body] SimulatedDepositsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/deposits/{depositId}/reject")]
    Task<ApiResponse<bool>> Reject(string depositId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/deposits/{depositId}/reverse")]
    Task<ApiResponse<bool>> Reverse(string depositId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/deposits/{depositId}/settle")]
    Task<ApiResponse<bool>> Settle(string depositId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
