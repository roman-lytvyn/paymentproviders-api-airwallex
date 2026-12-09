using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexCardTransactionEventsApi
{
    [Get("/api/v1/issuing/card_transaction_events")]
    Task<ApiResponse<NonPciBookmarkedResultOfIssuingNonPciTransactionEvent>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/card_transaction_events/{id}")]
    Task<ApiResponse<NonPciTransactionEvent>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
