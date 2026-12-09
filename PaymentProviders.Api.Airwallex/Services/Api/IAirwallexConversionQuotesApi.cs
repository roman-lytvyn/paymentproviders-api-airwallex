using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexConversionQuotesApi
{
    [Post("/api/v1/pa/conversion_quotes/create")]
    Task<ApiResponse<ConversionQuote>> Create([Body] ConversionQuotesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/conversion_quotes/{id}")]
    Task<ApiResponse<ConversionQuote>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
