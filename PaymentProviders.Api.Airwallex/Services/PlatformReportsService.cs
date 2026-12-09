using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PlatformReportsService
{
    private readonly AirwallexTransport _transport;

    internal PlatformReportsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Platform Report. Create a new report. This request triggers an Airwallex job to generate a new report. A report id is returned that can then be used to retrieve the download link for that file (Get Platform report).</summary>
    public Task<AirwallexResponse<CreateScaleReportRes>> CreateAsync(PlatformReportsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformReportsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Platform Report. Retrieve the download URL of a report once the report is ready. Subscribe to the <c>Platform Report</c> webhook in the Airwallex webapp to be notified when the report that you have requested is ready. The download link obtained is only valid for 1 minute, due to security considerations. If clients opens the link within 1 minute, the report download can be completed even if the total download time takes longer than 1 minute.</summary>
    public Task<AirwallexResponse<GetScaleReportRes>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlatformReportsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
