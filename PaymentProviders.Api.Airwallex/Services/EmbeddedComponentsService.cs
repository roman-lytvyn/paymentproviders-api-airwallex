using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class EmbeddedComponentsService
{
    private readonly AirwallexTransport _transport;

    internal EmbeddedComponentsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Authorize an Account. Authorize the platform itself, or a connected account with header <c>x-on-behalf-of</c> to use embedded components. Platforms can embed core Airwallex functionalities directly into their website through our pre-built components, avoiding a redirect experience. Key features include: * Dynamic adjustment of UI to meet local compliance requirements, based on country and business model * Conversion-optimized flow leveraging Airwallex’s own product improvements * Customized theming to reflect your company’s brand For a list of components supported via this API, see Payouts, Onboarding, Risk and Compliance support in Airwallex.js. Contact your Airwallex Account Manager to start using components.</summary>
    public Task<AirwallexResponse<DropInSDKAuthorizeRes>> AuthorizeAsync(EmbeddedComponentsAuthorizeRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EmbeddedComponentsApi.Authorize(request, _transport.Headers(requestOptions), cancellationToken));
}
