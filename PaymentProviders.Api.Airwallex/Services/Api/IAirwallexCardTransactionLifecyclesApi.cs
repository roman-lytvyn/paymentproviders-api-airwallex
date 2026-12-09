using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexCardTransactionLifecyclesApi
{
    [Get("/api/v1/issuing/lifecycles")]
    Task<ApiResponse<NonPciBookmarkedResultOfIssuingNonPciLifecycle>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/lifecycles/{id}")]
    Task<ApiResponse<NonPciLifecycle>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
