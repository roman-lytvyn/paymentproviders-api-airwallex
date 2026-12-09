using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PaymentSourcesService
{
    private readonly AirwallexTransport _transport;

    internal PaymentSourcesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Payment Source. Creates a PaymentSource using a linked payment method from a supported Payment Service Provider (PSP). When Airwallex Payments is used as the PSP, you can create a PaymentSource with a PaymentMethod authorized for merchant-initiated payments. This authorization can be obtained in two ways: - Indirectly, by creating a PaymentIntent with <c>payment_consent.next_triggered_by=merchant</c>, and <c>payment_consent.merchant_trigger_reason=unscheduled</c>. - Directly, by creating a PaymentConsent with <c>next_triggered_by=merchant</c>, and <c>merchant_trigger_reason=unscheduled</c>. For more details, refer to the PaymentIntents API and PaymentConsents API documentation.</summary>
    public Task<AirwallexResponse<BillingPaymentSource>> CreateAsync(PaymentSourcesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentSourcesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Payment Sources. Retrieves a list of Payment Sources based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponsePaymentSource>> ListAsync(PaymentSourcesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentSourcesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Payment Source. Retrieves the details of a Payment Source.</summary>
    public Task<AirwallexResponse<BillingPaymentSource>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentSourcesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
