using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexCouponsApi
{
    [Post("/api/v1/billing/coupons/create")]
    Task<ApiResponse<Coupon>> Create([Body] CouponsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/coupons")]
    Task<ApiResponse<CursorPaginationClientApiResponseCoupon>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/coupons/{id}")]
    Task<ApiResponse<Coupon>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/coupons/{id}/update")]
    Task<ApiResponse<Coupon>> Update(string id, [Body] CouponsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
