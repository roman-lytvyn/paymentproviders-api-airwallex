using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Airwallex.Auth;

/// <summary>
/// Adds the access token to every request, logging in with the API key and renewing the token as needed. A request that
/// already carries an <c>Authorization</c> header is sent as it is.
/// </summary>
internal sealed class AirwallexAuthHandler : DelegatingHandler
{
	private static readonly TimeSpan Margin = TimeSpan.FromMinutes(1);
	private static readonly TimeSpan DefaultLifetime = TimeSpan.FromMinutes(30);

	private readonly AirwallexApiSettings _settings;
	private readonly Uri _loginAddress;
	private readonly SemaphoreSlim _lock = new(1, 1);
	private string? _token;
	private DateTimeOffset _expires;

	public AirwallexAuthHandler(AirwallexApiSettings settings, Uri address, HttpMessageHandler inner) : base(inner)
	{
		_settings = settings;
		_loginAddress = new Uri(address.AbsoluteUri.TrimEnd('/') + "/api/v1/authentication/login");
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request.Headers.Authorization != null)
			return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

		var token = await TokenAsync(cancellationToken).ConfigureAwait(false);
		if (token.Failure != null)
		{
			token.Failure.RequestMessage = request;
			return token.Failure;
		}

		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);
		var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
		if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
			Forget(token.Value!);
		return response;
	}

	private async Task<(string? Value, HttpResponseMessage? Failure)> TokenAsync(CancellationToken cancellationToken)
	{
		await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			if (_token != null && DateTimeOffset.UtcNow < _expires)
				return (_token, null);

			using var request = new HttpRequestMessage(HttpMethod.Post, _loginAddress) { Content = new StringContent("", Encoding.UTF8, "application/json") };
			request.Headers.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Airwallex", typeof(AirwallexAuthHandler).Assembly.GetName().Version?.ToString(3)));
			request.Headers.TryAddWithoutValidation("x-client-id", _settings.ClientId);
			request.Headers.TryAddWithoutValidation("x-api-key", _settings.ApiKey);
			if (!string.IsNullOrEmpty(_settings.LoginAs))
				request.Headers.TryAddWithoutValidation("x-login-as", _settings.LoginAs);
			if (!string.IsNullOrEmpty(_settings.ApiVersion))
				request.Headers.TryAddWithoutValidation("x-api-version", _settings.ApiVersion);

			var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
			var text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
			JObject? json = null;
			if (response.IsSuccessStatusCode)
			{
				try
				{
					json = JObject.Parse(text);
				}
				catch (Newtonsoft.Json.JsonException)
				{
					// handled below
				}
			}

			var token = json?.Value<string>("token");
			if (token == null)
			{
				// the answer of the login becomes the answer of the call
				response.Content = new StringContent(text, Encoding.UTF8, "application/json");
				return (null, response);
			}

			response.Dispose();
			_token = token;
			_expires = Expiry(json!.Value<string>("expires_at")) - Margin;
			return (_token, null);
		}
		finally
		{
			_lock.Release();
		}
	}

	// expires_at looks like 2021-03-22T11:04:31+0000
	private static DateTimeOffset Expiry(string? text)
	{
		if (text != null && System.Text.RegularExpressions.Regex.IsMatch(text, @"[+-]\d{4}$"))
			text = text.Substring(0, text.Length - 2) + ":" + text.Substring(text.Length - 2);

		return DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var value)
			? value
			: DateTimeOffset.UtcNow + DefaultLifetime;
	}

	private void Forget(string token)
	{
		_lock.Wait();
		try
		{
			if (_token == token)
				_token = null;
		}
		finally
		{
			_lock.Release();
		}
	}
}
