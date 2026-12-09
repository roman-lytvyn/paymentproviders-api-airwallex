using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexSimulatedBillingApi
{
    [Post("/api/v1/simulation/billing/payment_sources/{id}/fail_next_autocharge")]
    Task<ApiResponse<SimulationSandboxOnlyPaymentSource>> FailPaymentSourceNextAutocharge(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
