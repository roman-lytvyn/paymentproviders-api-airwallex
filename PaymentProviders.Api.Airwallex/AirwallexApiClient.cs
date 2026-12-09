using PaymentProviders.Api.Airwallex.Auth;
using PaymentProviders.Api.Airwallex.Transport;
using PaymentProviders.Api.Core;

namespace PaymentProviders.Api.Airwallex;

/// <summary>
/// Entry point of the Airwallex API. Each resource is a property with its operations; every call
/// returns an <see cref="AirwallexResponse{T}"/> and never throws for API errors. Create it once and share it:
/// it logs in with the API key, keeps the access token and renews it before it expires.
/// </summary>
public sealed partial class AirwallexApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Client id, API key and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public AirwallexApiClient(AirwallexApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.ClientId) || string.IsNullOrWhiteSpace(settings.ApiKey))
			throw new ArgumentException("ClientId and ApiKey are required.", nameof(settings));

		var production = settings.Environment == AirwallexEnvironment.Production;
		var address = production ? "https://api.airwallex.com" : "https://api.sandbox.airwallex.com";
		var filesAddress = production ? "https://files.airwallex.com" : "https://files.sandbox.airwallex.com";
		HttpMessageHandler transportHandler = new AirwallexAuthHandler(settings, new Uri(address), innerHandler ?? new HttpClientHandler());
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri(address) };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Airwallex", typeof(AirwallexApiClient).Assembly.GetName().Version?.ToString(3)));
		var filesClient = new HttpClient(handler, false) { BaseAddress = new Uri(filesAddress) };
		filesClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Airwallex", typeof(AirwallexApiClient).Assembly.GetName().Version?.ToString(3)));
		if (settings.Timeout != null)
		{
			httpClient.Timeout = settings.Timeout.Value;
			filesClient.Timeout = settings.Timeout.Value;
		}

		CreateServices(new AirwallexTransport(settings, name => name == "files" ? filesClient : httpClient));
	}

	/// <summary>Creates a client. The sandbox is the default; pass <see cref="AirwallexEnvironment.Production"/> to move real money.</summary>
	/// <param name="clientId">The client id of the API key.</param>
	/// <param name="apiKey">The API key.</param>
	/// <param name="environment">The environment to use.</param>
	public static AirwallexApiClient Create(string clientId, string apiKey, AirwallexEnvironment environment = AirwallexEnvironment.Sandbox) =>
		new(new AirwallexApiSettings { ClientId = clientId, ApiKey = apiKey, Environment = environment });
}
