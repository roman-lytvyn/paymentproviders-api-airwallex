using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexInvitationLinksApi
{
    [Post("/api/v1/accounts/invitation_links/create")]
    Task<ApiResponse<AccountLink>> Create([Body] InvitationLinksCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/accounts/invitation_links/{id}")]
    Task<ApiResponse<AccountLink>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
