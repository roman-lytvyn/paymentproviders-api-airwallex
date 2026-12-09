using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.Airwallex.Webhooks;

namespace PaymentProviders.Api.Airwallex.UnitTests;

public class WebhookTests
{
	private const string Body = "{\"id\":\"evt_1\",\"name\":\"payment_attempt.authorized\",\"account_id\":\"acct_1\",\"data\":{\"object\":{\"id\":\"att_1\"}},\"created_at\":\"2019-10-22T01:54:09+0000\",\"version\":\"2024-02-22\"}";

	private static string Sign(string secret, string timestamp, string body)
	{
		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
		return BitConverter.ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(timestamp + body))).Replace("-", "").ToLowerInvariant();
	}

	[Test]
	public void AcceptsTheSignatureOfTimestampAndBody()
	{
		var verifier = new AirwallexWebhookVerifier("whsec_1");
		Assert.That(verifier.Verify("1357872222592", Sign("whsec_1", "1357872222592", Body), Body), Is.True);
	}

	[Test]
	public void AcceptsAnyOfSeveralSecrets()
	{
		var verifier = new AirwallexWebhookVerifier("old", "new");
		Assert.That(verifier.Verify("1", Sign("new", "1", Body), Body), Is.True);
	}

	[Test]
	public void RejectsOtherSecretsBodiesAndTimestamps()
	{
		var verifier = new AirwallexWebhookVerifier("whsec_1");
		var signature = Sign("whsec_1", "1", Body);

		Assert.That(verifier.Verify("1", Sign("other", "1", Body), Body), Is.False);
		Assert.That(verifier.Verify("1", signature, Body + " "), Is.False);
		Assert.That(verifier.Verify("2", signature, Body), Is.False);
		Assert.That(verifier.Verify(null, signature, Body), Is.False);
		Assert.That(verifier.Verify("1", null, Body), Is.False);
		Assert.That(verifier.Verify("1", signature, ""), Is.False);
	}

	[Test]
	public void ChecksTheTolerance()
	{
		var verifier = new AirwallexWebhookVerifier("whsec_1");
		var now = DateTimeOffset.FromUnixTimeMilliseconds(1_700_000_000_000);
		var timestamp = (1_700_000_000_000 - 60_000).ToString();
		var signature = Sign("whsec_1", timestamp, Body);

		Assert.That(verifier.Verify(timestamp, signature, Body, TimeSpan.FromMinutes(5), now), Is.True);
		Assert.That(verifier.Verify(timestamp, signature, Body, TimeSpan.FromSeconds(30), now), Is.False);
	}

	[Test]
	public void ReadsTheEvent()
	{
		var evt = AirwallexWebhookVerifier.Parse(Body);

		Assert.That(evt.Id, Is.EqualTo("evt_1"));
		Assert.That(evt.Name, Is.EqualTo(AirwallexEventName.PaymentAttemptAuthorized));
		Assert.That(evt.AccountId, Is.EqualTo("acct_1"));
		Assert.That(evt.Version, Is.EqualTo("2024-02-22"));
		Assert.That(evt.PaymentAttempt!.Id, Is.EqualTo("att_1"));
	}

	[Test]
	public void RequiresASecret()
	{
		Assert.Throws<ArgumentException>(() => new AirwallexWebhookVerifier());
		Assert.Throws<ArgumentException>(() => new AirwallexWebhookVerifier(" "));
	}
}
