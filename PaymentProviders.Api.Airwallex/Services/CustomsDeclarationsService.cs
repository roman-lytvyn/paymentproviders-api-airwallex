using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class CustomsDeclarationsService
{
    private readonly AirwallexTransport _transport;

    internal CustomsDeclarationsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Customs Declaration. Start the declaration process by creating a customs declaration. Please note that sub_order fields are required. If there is no need to split your original order, please fill the sub_order fields with your original order information for declaration. In this case, remember to use the provider_order_id in the response for your order information/shipment information declaration.</summary>
    public Task<AirwallexResponse<CustomsDeclaration>> CreateAsync(CustomsDeclarationsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomsDeclarationsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Redeclare a Customs Declaration. Redeclare an existing customs declaration. <c>SHANGHAI_CBT</c> does not support redeclaration after a successful declaration.</summary>
    public Task<AirwallexResponse<CustomsDeclaration>> RedeclareAsync(string id, CustomsDeclarationsRedeclareRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomsDeclarationsApi.Redeclare(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Customs Declaration. Retrieve an existing customs declaration.</summary>
    public Task<AirwallexResponse<CustomsDeclaration>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomsDeclarationsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Update a Customs Declaration. Update an existing customs declaration. <c>SHANGHAI_CBT</c> does not support update after a successful declaration.</summary>
    public Task<AirwallexResponse<CustomsDeclaration>> UpdateAsync(string id, CustomsDeclarationsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomsDeclarationsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
