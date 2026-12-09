using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PaymentMethodsService
{
    private readonly AirwallexTransport _transport;

    internal PaymentMethodsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Payment Method. Create a Payment Method which can be referenced by Payment Consent. Alternatively you can directly provide entire payload of new Payment Method when verifying the Payment Consent, and then a Payment Method will be generated for you automatically during the process, which can be re-used for other Payment Consent later.</summary>
    public Task<AirwallexResponse<PaymentMethod>> CreateAsync(PaymentMethodsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Disable a Payment Method. Disable Payment Method by unique identifier. The Payment Method status would become <c>DISABLED</c>.</summary>
    public Task<AirwallexResponse<PaymentMethod>> DisableAsync(string id, PaymentMethodsDisableRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodsApi.Disable(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Payment Methods. List all Payment Methods.</summary>
    public Task<AirwallexResponse<PaymentMethodsListResponse>> ListAsync(PaymentMethodsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Payment Method. Retrieve Payment Method by unique identifier.</summary>
    public Task<AirwallexResponse<PaymentMethod>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Payment Method. Depending on the <c>payment_method_type</c>, you may update some of the details contained within.</summary>
    public Task<AirwallexResponse<PaymentMethod>> UpdateAsync(string id, PaymentMethodsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
