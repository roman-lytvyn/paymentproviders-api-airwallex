using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class BillingCheckoutsService
{
    private readonly AirwallexTransport _transport;

    internal BillingCheckoutsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>5|Cancel a Billing Checkout. A Billing Checkout in ACTIVE status can be cancelled. Once cancelled, the customer will no longer be able to complete the checkout and will see an error message when attempting to load it.</summary>
    public Task<AirwallexResponse<Checkout>> CancelAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingCheckoutsApi.Cancel(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Billing Checkout. Creates a Billing Checkout object.</summary>
    public Task<AirwallexResponse<Checkout>> CreateAsync(BillingCheckoutsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingCheckoutsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Billing Checkouts. Retrieves a list of Billing Checkouts based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseBillingCheckout>> ListAsync(BillingCheckoutsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingCheckoutsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Billing Checkout. Retrieves a Billing Checkout.</summary>
    public Task<AirwallexResponse<Checkout>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingCheckoutsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Billing Checkout. Updates a Billing Checkout object.</summary>
    public Task<AirwallexResponse<Checkout>> UpdateAsync(string id, BillingCheckoutsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingCheckoutsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
