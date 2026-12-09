using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSimulatedLinkedAccountsApi
{
    [Post("/api/v1/simulation/linked_accounts/{linkedAccountId}/mandate/accept")]
    Task<ApiResponse<bool>> AcceptMandate(string linkedAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/linked_accounts/{linkedAccountId}/mandate/cancel")]
    Task<ApiResponse<bool>> CancelMandate(string linkedAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/linked_accounts/{linkedAccountId}/fail_microdeposits")]
    Task<ApiResponse<bool>> FailMicrodeposits(string linkedAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/simulation/linked_accounts/{linkedAccountId}/mandate/reject")]
    Task<ApiResponse<bool>> RejectMandate(string linkedAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
