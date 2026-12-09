using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ConfirmationLettersService
{
    private readonly AirwallexTransport _transport;

    internal ConfirmationLettersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Confirmation Letter. Given a transaction id , to generate confirmation letter , return as file stream, currently support deposit and payment.</summary>
    public Task<AirwallexResponse> CreateAsync(ConfirmationLettersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.ConfirmationLettersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));
}
