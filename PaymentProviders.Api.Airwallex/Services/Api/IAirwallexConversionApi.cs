using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexConversionApi
{
    [Post("/api/v1/fx/conversions/create")]
    Task<ApiResponse<Conversion>> Create([Body] ConversionCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/fx/conversions")]
    Task<ApiResponse<ConversionListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/fx/conversions/{conversionId}")]
    Task<ApiResponse<Conversion>> Get(string conversionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
