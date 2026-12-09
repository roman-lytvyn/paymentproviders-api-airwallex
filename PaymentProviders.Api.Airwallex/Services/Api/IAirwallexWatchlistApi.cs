using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexWatchlistApi
{
    [Post("/api/v1/risk/watchlist/create")]
    Task<ApiResponse<ListItem>> Create([Body] WatchlistCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/risk/watchlist")]
    Task<ApiResponse<ListCursorBasedPagedQueryResult>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/risk/watchlist/{itemId}")]
    Task<ApiResponse<ListItem>> Get(string itemId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/risk/watchlist/{itemId}/update")]
    Task<ApiResponse<ListItem>> Update(string itemId, [Body] WatchlistUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
