using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexFraudFeedbackApi
{
    [Post("/api/v1/risk/issuing/fraud_feedback")]
    Task<ApiResponse<UserAuthorizationRespond>> Issuing([Body] FraudFeedbackIssuingRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
