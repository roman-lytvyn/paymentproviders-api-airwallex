namespace PaymentProviders.Api.Airwallex;

/// <summary>Connection settings of an <see cref="AirwallexApiClient"/>.</summary>
public class AirwallexApiSettings
{
	/// <summary>The client id of the API key (sent as <c>x-client-id</c> when logging in).</summary>
	public string ClientId { get; set; } = null!;

	/// <summary>The API key (sent as <c>x-api-key</c> when logging in).</summary>
	public string ApiKey { get; set; } = null!;

	/// <summary>
	/// The id of a connected account to log in as (<c>x-login-as</c>); every call is then made on behalf of that account.
	/// Not sent when not set.
	/// </summary>
	public string? LoginAs { get; set; }

	/// <summary>The environment to use; the sandbox when not set.</summary>
	public AirwallexEnvironment Environment { get; set; } = AirwallexEnvironment.Sandbox;

	/// <summary>The API version, a date such as <c>2020-04-30</c>, sent as <c>x-api-version</c> on every call. When not set, the version of the account applies.</summary>
	public string? ApiVersion { get; set; }

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
