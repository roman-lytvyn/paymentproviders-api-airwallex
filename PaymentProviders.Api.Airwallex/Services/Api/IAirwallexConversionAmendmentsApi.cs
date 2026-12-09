using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexConversionAmendmentsApi
{
    [Post("/api/v1/fx/conversion_amendments/create")]
    Task<ApiResponse<ConversionAmendment>> Create([Body] ConversionAmendmentsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/fx/conversion_amendments")]
    Task<ApiResponse<ConversionAmendmentsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/fx/conversion_amendments/quote")]
    Task<ApiResponse<ConversionAmendmentQuote>> Quote([Body] ConversionAmendmentsQuoteRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/fx/conversion_amendments/{conversionAmendmentId}")]
    Task<ApiResponse<ConversionAmendment>> Get(string conversionAmendmentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
