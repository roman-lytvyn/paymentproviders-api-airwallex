using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class FraudFeedbackService
{
    private readonly AirwallexTransport _transport;

    internal FraudFeedbackService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Fraud Feedback (Issuing). Create a confirmation on whether a transaction was authorized by the cardholder.</summary>
    public Task<AirwallexResponse<UserAuthorizationRespond>> IssuingAsync(FraudFeedbackIssuingRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FraudFeedbackApi.Issuing(request, _transport.Headers(requestOptions), cancellationToken));
}
