using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class RatesService
{
    private readonly AirwallexTransport _transport;

    internal RatesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Retrieve a Current Rate. Retrieve a current rate for the buy/sell currency and amount. Note that the amount is validated against the upper conversion limit to ensure that a conversion for the specified amount can be executed.</summary>
    public Task<AirwallexResponse<FxRates>> GetCurrentAsync(string buyCurrency, string sellCurrency, RatesGetCurrentOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RatesApi.GetCurrent(AirwallexQuery.From(options?.ToQuery()).Add("buy_currency", buyCurrency).Add("sell_currency", sellCurrency).Values, _transport.Headers(requestOptions), cancellationToken));
}
