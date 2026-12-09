using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PaymentIntentsService
{
    private readonly AirwallexTransport _transport;

    internal PaymentIntentsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>9|Cancel a Payment Intent. A Payment Intent can be cancelled when it is in one of these statuses: <c>REQUIRES_PAYMENT_METHOD</c>, <c>REQUIRES_CUSTOMER_ACTION</c>, <c>REQUIRES_CAPTURE</c>. Any outstanding, un-captured funds will be refunded once cancelled.</summary>
    public Task<AirwallexResponse<PaymentIntentSingle>> CancelAsync(string id, PaymentIntentsCancelRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.Cancel(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Capture a Payment Intent. Capture funds that have been confirmed but have not yet been captured or have only been captured partially. A Payment Intent is capturable if <c>auto_capture=false</c> and its <c>next_action</c> indicates that capture is required.</summary>
    public Task<AirwallexResponse<PaymentIntentSingle>> CaptureAsync(string id, PaymentIntentsCaptureRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.Capture(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Confirm a Payment Intent. Call this endpoint when your customer is ready to make a payment as per the details in the Payment Intent. At a minimum, a Payment Method must be set as the funding source of the payment. This is done by providing a <c>payment_method</c> object when confirming the Payment Intent.</summary>
    public Task<AirwallexResponse<PaymentIntentSingle>> ConfirmAsync(string id, PaymentIntentsConfirmRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.Confirm(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Continue To Confirm a Payment Intent. In certain scenarios (i.e. 3DS and DCC), customer is required to provide additional information multiple times after the initial confirmation request.</summary>
    public Task<AirwallexResponse<PaymentIntentSingle>> ConfirmContinueAsync(string id, PaymentIntentsConfirmContinueRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.ConfirmContinue(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Payment Intent. Start collecting payment from your customer by creating a Payment Intent. The payment <c>amount</c> and <c>currency</c>, as well as the merchant order unique identifier must be provided.</summary>
    public Task<AirwallexResponse<PaymentIntentSingle>> CreateAsync(PaymentIntentsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|Increment Authorization for a Payment Intent. Allows you to authorize additional funds on an existing Payment Intent before capture. This is useful when the final payment amount is not known upfront, such as in hotel or car rental scenarios. Only a single capture and clearing occurs for the final authorized amount.</summary>
    public Task<AirwallexResponse<PaymentIntentSingle>> IncrementAuthorizationAsync(string id, PaymentIntentsIncrementAuthorizationRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.IncrementAuthorization(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Payment Intents. List all Payment Intents.</summary>
    public Task<AirwallexResponse<PaymentIntentsListResponse>> ListAsync(PaymentIntentsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Payment Intent. Retrieve a Payment Intent by unique identifier.</summary>
    public Task<AirwallexResponse<PaymentIntentSingle>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Payment Intent. Update properties on a Payment Intent. Some properties are only allowed to be updated in <c>REQUIRES_PAYMENT_METHOD</c> or <c>REQUIRES_CUSTOMER_ACTION</c> status. Depending on which properties you update and the status of Payment Intent, you might need to confirm the Payment Intent again. For example, updating the <c>currency</c> and <c>amount</c> in <c>REQUIRES_CUSTOMER_ACTION</c> status always requires you to confirm the Payment Intent again. The update behavior follows these principles: 1\. Omitted fields in the request payload will be ignored and have no impact on the existing value. 2\. Provided fields in the request payload will be merged to the existing data(except for array fields, it will be a full replacement). 3\. Conditional fields can be nullified by passing a null value or empty value(for string type only).</summary>
    public Task<AirwallexResponse<PaymentIntentSingle>> UpdateAsync(string id, PaymentIntentsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
