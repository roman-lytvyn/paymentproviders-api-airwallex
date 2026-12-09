using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PaymentAttemptsService
{
    private readonly AirwallexTransport _transport;

    internal PaymentAttemptsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all Payment Attempts. List all Payment Attempts. Specify a value for <c>payment_intent_id</c> to list the Payment Attempts made on the Payment Intent. You may filter out the results further by <c>method</c> and/or <c>status</c>.</summary>
    public Task<AirwallexResponse<PaymentAttemptsListResponse>> ListAsync(PaymentAttemptsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAttemptsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Payment Attempt.</summary>
    public Task<AirwallexResponse<PaymentAttempt>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAttemptsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
