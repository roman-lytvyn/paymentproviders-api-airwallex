using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class QuotesService
{
    private readonly AirwallexTransport _transport;

    internal QuotesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Quote. The Quote endpoint gives the user a guaranteed rate for an agreed period of time.</summary>
    public Task<AirwallexResponse<FxQuote>> CreateAsync(QuotesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.QuotesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Quote. Get a specific quote by specifying the <c>quote_id</c>.</summary>
    public Task<AirwallexResponse<FxQuote>> GetAsync(string quoteId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.QuotesApi.Get(quoteId, _transport.Headers(requestOptions), cancellationToken));
}
