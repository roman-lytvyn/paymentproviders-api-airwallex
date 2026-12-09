using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Webhooks;

/// <summary>
/// Checks that a webhook comes from Airwallex: <c>x-signature</c> holds the hexadecimal HMAC-SHA256 of the
/// <c>x-timestamp</c> header followed by the raw body, keyed with the secret of the notification URL.
/// </summary>
public class AirwallexWebhookVerifier
{
	private readonly byte[][] _keys;

	/// <param name="secrets">The secrets of the notification URL to accept, for example the old and the new one.</param>
	public AirwallexWebhookVerifier(params string[] secrets)
	{
		if (secrets == null || secrets.Length == 0 || secrets.Any(string.IsNullOrWhiteSpace))
			throw new ArgumentException("A secret is required.", nameof(secrets));

		_keys = secrets.Select(secret => Encoding.UTF8.GetBytes(secret)).ToArray();
	}

	/// <summary>Checks the signature only.</summary>
	/// <param name="timestamp">Value of the <c>x-timestamp</c> header.</param>
	/// <param name="signature">Value of the <c>x-signature</c> header.</param>
	/// <param name="body">The request body exactly as received; it must not be parsed and written again.</param>
	public bool Verify(string? timestamp, string? signature, string? body)
	{
		if (string.IsNullOrEmpty(timestamp) || string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(body))
			return false;

		var content = Encoding.UTF8.GetBytes(timestamp + body);
		var matched = false;
		foreach (var key in _keys)
		{
			using var hmac = new HMACSHA256(key);
			var expected = BitConverter.ToString(hmac.ComputeHash(content)).Replace("-", "").ToLowerInvariant();
			matched |= Equal(expected, signature!);
		}

		return matched;
	}

	/// <summary>Checks the signature and that the timestamp, in milliseconds since 1970, is within <paramref name="tolerance"/> of <paramref name="now"/>.</summary>
	public bool Verify(string? timestamp, string? signature, string? body, TimeSpan tolerance, DateTimeOffset now) =>
		Verify(timestamp, signature, body)
		&& long.TryParse(timestamp, out var milliseconds)
		&& (now - DateTimeOffset.FromUnixTimeMilliseconds(milliseconds)).Duration() <= tolerance;

	/// <summary>Reads a verified webhook.</summary>
	public static AirwallexWebhookEvent Parse(string body) =>
		JsonConvert.DeserializeObject<AirwallexWebhookEvent>(body, AirwallexTransport.JsonSettings)
		?? throw new ArgumentException("The body holds no webhook.", nameof(body));

	private static bool Equal(string expected, string signature)
	{
		if (expected.Length != signature.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < expected.Length; i++)
			difference |= expected[i] ^ char.ToLowerInvariant(signature[i]);
		return difference == 0;
	}
}
