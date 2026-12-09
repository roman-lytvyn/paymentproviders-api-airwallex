using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexMerchantBrandsApi
{
    [Get("/api/v1/issuing/merchant_brands")]
    Task<ApiResponse<NonPciBookmarkedResultOfIssuingNonPciMerchantBrand>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/merchant_brands/{id}")]
    Task<ApiResponse<NonPciMerchantBrand>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
