using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSimulatedAccountsApi
{
    [Post("/api/v1/simulation/account/amendments/{id}/approve")]
    Task<ApiResponse<SimulationAmendment>> ApproveAmendment(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/account/amendments/{id}/reject")]
    Task<ApiResponse<SimulationAmendment>> RejectAmendment(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/accounts/{accountId}/update_status")]
    Task<ApiResponse<SimulationAccount>> UpdateStatus(string accountId, [Body] SimulatedAccountsUpdateStatusRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
