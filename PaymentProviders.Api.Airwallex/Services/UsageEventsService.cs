using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class UsageEventsService
{
    private readonly AirwallexTransport _transport;

    internal UsageEventsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|Batch Ingest Usage Events. Ingest new usage events in a batch. The events are validated and processed asynchronously. If errors occur, webhook events will be published. Maximum 10 events per request.</summary>
    public Task<AirwallexResponse> BatchIngestAsync(UsageEventsBatchIngestRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.UsageEventsApi.BatchIngest(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Ingest a Usage Event. Ingest a single usage event. The event is validated synchronously, but is processed asynchronously. For higher rate limits, please use the Batch Ingest Usage Events API instead.</summary>
    public Task<AirwallexResponse<UsageEvent>> IngestAsync(UsageEventsIngestRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsageEventsApi.Ingest(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Void a Usage Event. Void a previous usage event ingested within 35 days.</summary>
    public Task<AirwallexResponse> VoidAsync(UsageEventsVoidRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.UsageEventsApi.Void(request, _transport.Headers(requestOptions), cancellationToken));
}
