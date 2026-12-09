using PaymentProviders.Api.Airwallex.Webhooks;
using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

public class WebhookAndSpendTests : TestsBase
{
	[Test]
	public async Task Webhook_IsCreatedReadChangedAndDeleted()
	{
		var webhooks = Client.Webhooks;
		var id = Ok(await webhooks.CreateAsync(new WebhooksCreateRequest
		{
			Url = "https://example.com/" + Unique("hook"),
			RequestId = RequestId(),
			Version = "2020-04-30",
			Events = new List<string> { AirwallexEventName.PaymentIntentCreated }
		})).Value!.Id!;

		Ok(await webhooks.GetAsync(id));
		Ok(await webhooks.UpdateAsync(id, new WebhooksUpdateRequest { Url = "https://example.com/" + Unique("hook") }));
		Ok(await webhooks.DeleteAsync(id));
	}

	[Test]
	public async Task Vendor_IsCreatedAndRead()
	{
		var vendors = Client.Vendors;
		var created = await vendors.CreateAsync(new VendorsCreateRequest { RequestId = RequestId(), Name = Unique("vendor"), CountryCode = AirwallexCountries.Us });
		Answered(created);
		if (!created.IsSuccess)
			Assert.Ignore("The sandbox account cannot create vendors.");

		Ok(await vendors.GetAsync(created.Value!.Id!));
	}
}
