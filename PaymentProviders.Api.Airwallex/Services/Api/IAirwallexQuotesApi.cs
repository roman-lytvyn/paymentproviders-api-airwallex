using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexQuotesApi
{
    [Post("/api/v1/fx/quotes/create")]
    Task<ApiResponse<FxQuote>> Create([Body] QuotesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/fx/quotes/{quoteId}")]
    Task<ApiResponse<FxQuote>> Get(string quoteId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
