using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PaymentLinksService
{
    private readonly AirwallexTransport _transport;

    internal PaymentLinksService(AirwallexTransport transport) => _transport = transport;

    /// <summary>6|Activate a Payment Link. Activates an inactive payment link.</summary>
    public Task<AirwallexResponse<PaymentLink>> ActivateAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Activate(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Payment Link. Create a new payment link.</summary>
    public Task<AirwallexResponse<PaymentLink>> CreateAsync(PaymentLinksCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Deactivate a Payment Link. Deactivates an active payment link.</summary>
    public Task<AirwallexResponse<PaymentLink>> DeactivateAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Deactivate(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Payment Links. Retrieves a list of payment links that a merchant has created previously.</summary>
    public Task<AirwallexResponse<PaymentLinksListResponse>> ListAsync(PaymentLinksListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Send a Payment Link. Send an email notification to shopper with a payment link.</summary>
    public Task<AirwallexResponse<string>> NotifyShopperAsync(string id, PaymentLinksNotifyShopperRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.NotifyShopper(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Payment Link. Retrieve information about an existing payment link.</summary>
    public Task<AirwallexResponse<PaymentLink>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Payment Link. Update attributes of an existing payment link.</summary>
    public Task<AirwallexResponse<PaymentLink>> UpdateAsync(string id, PaymentLinksUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
