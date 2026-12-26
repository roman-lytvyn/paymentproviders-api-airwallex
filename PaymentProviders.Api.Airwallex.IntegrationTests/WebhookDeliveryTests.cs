using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Webhooks;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>
/// Real sandbox deliveries to a webhook registered for the run, which subscribes to <see cref="WebhookLimits.Delivered"/>.
/// Skipped when no inbox is configured, see <see cref="WebhookInbox"/>.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private WebhookInbox? _inbox;
	private string? _webhook;
	private string? _secret;

	[OneTimeSetUp]
	public async Task Register()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");

		var webhooks = Client.Webhooks;
		_inbox = await WebhookInbox.ConnectAsync("airwallex");

		var listed = await webhooks.ListAsync(new WebhooksListOptions { PageSize = 100 });
		Answered(listed);
		foreach (var left in listed.Value?.Items ?? new List<ApiWebhook>())
			if (WebhookInbox.IsAbandoned(left.Url, "airwallex"))
				await webhooks.DeleteAsync(left.Id!);

		var created = Ok(await webhooks.CreateAsync(new WebhooksCreateRequest
		{
			RequestId = RequestId(),
			Url = _inbox.Url,
			Version = "2020-04-30",
			Events = WebhookLimits.Delivered.ToList()
		})).Value!;
		_webhook = created.Id;
		_secret = created.Secret;
	}

	[OneTimeTearDown]
	public async Task Remove()
	{
		if (_webhook != null)
			await Client.Webhooks.DeleteAsync(_webhook);
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task CustomerChanges_AreDeliveredSignedAndTyped()
	{
		var customers = Client.Customers;
		var id = Ok(await customers.CreateAsync(new CustomersCreateRequest
		{
			RequestId = RequestId(),
			MerchantCustomerId = Unique("customer"),
			FirstName = "Jane",
			LastName = "Doe",
			Email = Email()
		})).Value!.Id!;
		Ok(await customers.UpdateAsync(id, new CustomersUpdateRequest { RequestId = RequestId(), FirstName = "Janet" }));

		foreach (var name in new[] { AirwallexEventName.CustomerCreated, AirwallexEventName.CustomerUpdated })
		{
			var delivery = await _inbox!.WaitForAsync(candidate => candidate.Text.Contains(id) && candidate.Text.Contains($"\"{name}\""), Delivery, name);
			AssertSigned(delivery);

			var received = AirwallexWebhookVerifier.Parse(delivery.Text);
			Assert.That(received.Name, Is.EqualTo(name));
			Assert.That(received.Customer?.Id, Is.EqualTo(id));
			Assert.That(received.Other, Is.Null);
		}
	}

	private void AssertSigned(WebhookDelivery delivery)
	{
		// The delivery may have waited in the inbox, so the timestamp is allowed to be older than by default.
		var timestamp = delivery.Header("x-timestamp");
		var signature = delivery.Header("x-signature");

		Assert.That(new AirwallexWebhookVerifier(_secret!).Verify(timestamp, signature, delivery.Text, TimeSpan.FromMinutes(15), DateTimeOffset.UtcNow), Is.True, "The signature of a real delivery was not accepted.");
		Assert.That(new AirwallexWebhookVerifier(_secret!).Verify(timestamp, signature, delivery.Text + " "), Is.False);
		Assert.That(new AirwallexWebhookVerifier("another-secret").Verify(timestamp, signature, delivery.Text), Is.False);
	}
}
