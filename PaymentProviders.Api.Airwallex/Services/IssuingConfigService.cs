using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class IssuingConfigService
{
    private readonly AirwallexTransport _transport;

    internal IssuingConfigService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Retrieve the Issuing Config. Retrieves the default issuing settings configured for your account.</summary>
    public Task<AirwallexResponse<NonPciIssuingSetting>> ListAsync(AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IssuingConfigApi.List(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Update the Issuing Config. Update issuing config (currently only support remote call config update).</summary>
    public Task<AirwallexResponse<NonPciIssuingSetting>> UpdateAsync(IssuingConfigUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IssuingConfigApi.Update(request, _transport.Headers(requestOptions), cancellationToken));
}
