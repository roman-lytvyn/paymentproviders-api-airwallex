using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexEmbeddedComponentsApi
{
    [Post("/api/v1/authentication/authorize")]
    Task<ApiResponse<DropInSDKAuthorizeRes>> Authorize([Body] EmbeddedComponentsAuthorizeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
