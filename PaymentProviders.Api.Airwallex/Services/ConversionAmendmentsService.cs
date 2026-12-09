using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ConversionAmendmentsService
{
    private readonly AirwallexTransport _transport;

    internal ConversionAmendmentsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create an Amendment. Create an amendment on a booked but unsettled conversion.</summary>
    public Task<AirwallexResponse<ConversionAmendment>> CreateAsync(ConversionAmendmentsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionAmendmentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Amendments. Retrieve all amendments associated with a conversion unique identifier. (Right now, since only full cancellations are supported, a conversion will only have up to 1 associated amendment.).</summary>
    public Task<AirwallexResponse<ConversionAmendmentsListResponse>> ListAsync(string conversionId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionAmendmentsApi.List(AirwallexQuery.From(null).Add("conversion_id", conversionId).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Create an Amendment Quote. Create an amendment quote on a booked but unsettled conversion. Get an indicative quote for the charge fee.</summary>
    public Task<AirwallexResponse<ConversionAmendmentQuote>> QuoteAsync(ConversionAmendmentsQuoteRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionAmendmentsApi.Quote(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve an Amendment. Retrieve the details of a specific amendment using the amendment unique identifier.</summary>
    public Task<AirwallexResponse<ConversionAmendment>> GetAsync(string conversionAmendmentId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionAmendmentsApi.Get(conversionAmendmentId, _transport.Headers(requestOptions), cancellationToken));
}
