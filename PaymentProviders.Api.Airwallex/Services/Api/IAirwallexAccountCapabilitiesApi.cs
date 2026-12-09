using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexAccountCapabilitiesApi
{
    [Post("/api/v1/account_capabilities/{id}/enable")]
    Task<ApiResponse<Response>> Enable(string id, [Body] AccountCapabilitiesEnableRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/account_capabilities/funding_limits")]
    Task<ApiResponse<AccountCapabilitiesListFundingLimitsResponse>> ListFundingLimits([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/account_capabilities/{id}")]
    Task<ApiResponse<Response>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
