using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PaymentAcceptanceReferenceDataService
{
	private readonly AirwallexTransport _transport;

	internal PaymentAcceptanceReferenceDataService(AirwallexTransport transport) => _transport = transport;

	/// <summary>Looks up the issuer of a card by its number or its first digits (sent as the <c>x-pan</c> header).</summary>
	public Task<AirwallexResponse<List<IssuerAccountRangeForMerchant>>> LookupBinAsync(string pan, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
	{
		var request = new HttpRequestMessage(HttpMethod.Get, "api/v1/pa/reference/bin/lookup");
		request.Headers.TryAddWithoutValidation("x-pan", pan ?? throw new System.ArgumentNullException(nameof(pan)));
		return _transport.SendRequestAsync<List<IssuerAccountRangeForMerchant>>("default", request, requestOptions, cancellationToken);
	}
}
