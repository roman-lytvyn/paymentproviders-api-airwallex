using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ConversionQuotesService
{
    private readonly AirwallexTransport _transport;

    internal ConversionQuotesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Conversion Quote. Create a new conversion quote for converting from merchant currency to shopper currency.</summary>
    public Task<AirwallexResponse<ConversionQuote>> CreateAsync(ConversionQuotesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionQuotesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Conversion Quote. Get a conversion quote by specifying its unique id.</summary>
    public Task<AirwallexResponse<ConversionQuote>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionQuotesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
