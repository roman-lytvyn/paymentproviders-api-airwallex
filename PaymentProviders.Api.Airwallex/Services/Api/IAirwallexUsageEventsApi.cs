using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexUsageEventsApi
{
    [Post("/api/v1/billing/usage_events/batch_ingest")]
    Task<ApiResponse<string>> BatchIngest([Body] UsageEventsBatchIngestRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/usage_events/ingest")]
    Task<ApiResponse<UsageEvent>> Ingest([Body] UsageEventsIngestRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/usage_events/void")]
    Task<ApiResponse<string>> Void([Body] UsageEventsVoidRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
