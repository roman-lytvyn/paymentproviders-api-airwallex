using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Airwallex.Transport;

internal sealed partial class AirwallexTransport
{
	public IDictionary<string, string> Headers(AirwallexRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		var version = requestOptions?.ApiVersion ?? _settings.ApiVersion;
		if (!string.IsNullOrEmpty(version))
			headers["x-api-version"] = version!;
		if (!string.IsNullOrEmpty(requestOptions?.OnBehalfOf))
			headers["x-on-behalf-of"] = requestOptions!.OnBehalfOf!;
		if (!string.IsNullOrEmpty(requestOptions?.JwtOAuthClientId))
			headers["x-jwt-oauth-client-id"] = requestOptions!.JwtOAuthClientId!;
		if (!string.IsNullOrEmpty(requestOptions?.JwtType))
			headers["x-jwt-type"] = requestOptions!.JwtType!;
		return headers;
	}

	// { code, message, source, details }
	private static AirwallexError ParseError(string? body, HttpStatusCode status)
	{
		if (ReadObject(body) is JObject json)
		{
			var error = new AirwallexError
			{
				Code = Value(json, "code"),
				Message = Value(json, "message"),
				Source = Value(json, "source"),
				Details = json["details"]
			};

			if (error.Code != null || error.Message != null)
				return error;
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static string? Value(JObject json, string name) =>
		json[name] is { Type: JTokenType.String } token ? token.ToString() : null;

	private static AirwallexError Unreadable(string message) => new() { Message = message };
}
