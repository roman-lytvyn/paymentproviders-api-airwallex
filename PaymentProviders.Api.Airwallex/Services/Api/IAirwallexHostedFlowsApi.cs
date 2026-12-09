using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexHostedFlowsApi
{
    [Post("/api/v1/hosted_flows/{id}/authorize")]
    Task<ApiResponse<AuthorizedAWXHostedFlow>> Authorize(string id, [Body] HostedFlowsAuthorizeRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/hosted_flows/create")]
    Task<ApiResponse<AWXHostedFlow>> Create([Body] HostedFlowsCreateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/hosted_flows/{id}")]
    Task<ApiResponse<AWXHostedFlow>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
