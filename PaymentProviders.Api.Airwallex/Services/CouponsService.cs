using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class CouponsService
{
    private readonly AirwallexTransport _transport;

    internal CouponsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Coupon. Creates a new coupon template that can be redeemed in purchases.</summary>
    public Task<AirwallexResponse<Coupon>> CreateAsync(CouponsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CouponsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Coupons. Get a list of coupons.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseCoupon>> ListAsync(CouponsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CouponsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Coupon. Retrieves the coupon details by the ID.</summary>
    public Task<AirwallexResponse<Coupon>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CouponsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Coupon. Updates a coupon. Before first redemption, all fields can be adjusted; after redemption, only non-billing fields (name, description, expires_at, metadata) can be updated to maintain contractual integrity.</summary>
    public Task<AirwallexResponse<Coupon>> UpdateAsync(string id, CouponsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CouponsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
