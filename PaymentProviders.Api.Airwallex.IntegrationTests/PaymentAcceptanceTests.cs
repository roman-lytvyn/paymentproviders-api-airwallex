using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

public class PaymentAcceptanceTests : TestsBase
{
	[Test]
	public async Task Customer_IsCreatedReadChangedAndListed()
	{
		var customers = Client.Customers;
		var created = Ok(await customers.CreateAsync(new CustomersCreateRequest
		{
			RequestId = RequestId(),
			MerchantCustomerId = Unique("customer"),
			FirstName = "Jane",
			LastName = "Doe",
			Email = Email()
		}));
		var id = created.Value!.Id!;

		Assert.That(Ok(await customers.GetAsync(id)).Value!.FirstName, Is.EqualTo("Jane"));
		Assert.That(Ok(await customers.UpdateAsync(id, new CustomersUpdateRequest { RequestId = RequestId(), FirstName = "Janet" })).Value!.FirstName, Is.EqualTo("Janet"));
		Ok(await customers.ListAsync());
	}

	[Test]
	public async Task PaymentIntent_IsCreatedReadChangedAndCancelled()
	{
		var intents = Client.PaymentIntents;
		var attempt = await intents.CreateAsync(new PaymentIntentsCreateRequest
		{
			RequestId = RequestId(),
			MerchantOrderId = Unique("order"),
			Amount = 10.5m,
			Currency = AirwallexCurrencies.Usd,
			ReturnUrl = "https://example.com/return"
		});
		if (attempt.Error?.Code == "configuration_error")
			Assert.Ignore("The sandbox account is not set up to accept payments: " + attempt.Error.Message);
		var created = Ok(attempt);
		var id = created.Value!.Id!;

		Assert.That(Ok(await intents.GetAsync(id)).Value!.Amount, Is.EqualTo(10.5m));
		Ok(await intents.UpdateAsync(id, new PaymentIntentsUpdateRequest { RequestId = RequestId(), Descriptor = "Test order" }));
		Ok(await intents.ListAsync());
		Ok(await intents.CancelAsync(id, new PaymentIntentsCancelRequest { RequestId = RequestId() }));
	}

	[Test]
	public async Task UnknownPaymentIntent_IsNotFound()
	{
		Refused(await Client.PaymentIntents.GetAsync("int_does_not_exist"), System.Net.HttpStatusCode.NotFound, System.Net.HttpStatusCode.BadRequest);
	}

	[Test]
	public async Task PaymentLinks_AreListed()
	{
		Answered(await Client.PaymentLinks.ListAsync());
	}
}
