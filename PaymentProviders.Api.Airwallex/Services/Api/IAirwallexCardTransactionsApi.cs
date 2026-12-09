using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexCardTransactionsApi
{
    [Get("/api/v1/issuing/card_transactions")]
    Task<ApiResponse<NonPciBookmarkedResultOfIssuingNonPciCardTransaction>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/card_transactions/{id}")]
    Task<ApiResponse<NonPciCardTransaction>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
