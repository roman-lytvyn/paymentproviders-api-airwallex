using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ConversionService
{
    private readonly AirwallexTransport _transport;

    internal ConversionService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Conversion. Create a new conversion to be executed within your Airwallex wallet. To associate a conversion with a payout, use the Payment API. (Note: Some exotic currencies require conversions to be associated with payouts.) If using Quotes, users must provide a valid Quote ID in the conversion request. The key details of the conversion request such as buy_currency, sell_currency, and conversion_date (if specified) must match the quote details. Otherwise, users can leave the Quote ID field blank, resulting in the conversion being executed at the current market rate. On a conversion, populate both <c>buy_currency</c> and <c>sell_currency</c>, but define only one of either <c>buy_amount</c> or <c>sell_amount</c>. This populated amount defines the dealt (also known as fixed) side of the conversion. The other amount will be computed by Airwallex based on the exchange rate of the conversion. The minimum conversion limit per conversion is USD $1.</summary>
    public Task<AirwallexResponse<Conversion>> CreateAsync(ConversionCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Conversions. Retrieve conversions, using any combination of optional queryable parameters below. You may specify none, one of, or both <c>from_created_at</c> or <c>to_created_at</c> parameters. If none of these parameters are specified, results for the last 31 days will be returned. If only one of these parameters are specified, we will assume a 31-day range to calculate the other, undefined parameter. The conversions are returned in descending order, with the most recent transactions appearing first. Each queryable parameter below supports only one defined value at a time.</summary>
    public Task<AirwallexResponse<ConversionListResponse>> ListAsync(ConversionListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Conversion. Get a specific conversion by specifying the Airwallex <c>conversion_id</c>.</summary>
    public Task<AirwallexResponse<Conversion>> GetAsync(string conversionId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionApi.Get(conversionId, _transport.Headers(requestOptions), cancellationToken));
}
