using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

public class AccountTests : TestsBase
{
	[Test]
	public async Task Login_GivesATokenThatTheCallsUse()
	{
		var balances = Ok(await Client.Balances.ListCurrentAsync());

		Assert.That(balances.Value, Is.Not.Null);
	}

	[Test]
	public async Task Balances_HaveAHistory()
	{
		Answered(await Client.Balances.ListHistoryAsync());
	}

	[Test]
	public async Task ReferenceData_ListsSupportedCurrencies()
	{
		var currencies = Ok(await Client.ReferenceData.ListSupportedCurrenciesAsync());

		Assert.That(currencies.Value, Is.Not.Null);
	}

	[Test]
	public async Task Rates_AreCurrent()
	{
		Answered(await Client.Rates.GetCurrentAsync("EUR", "USD"));
	}

	[Test]
	public async Task Webhooks_AreListed()
	{
		Answered(await Client.Webhooks.ListAsync());
	}

	[Test]
	public async Task WrongKey_IsRefused()
	{
		var client = new AirwallexApiClient(new AirwallexApiSettings { ClientId = AirwallexTestConfig.ClientId ?? "x", ApiKey = "wrong" },
			innerHandler: new EndpointRecorder());
		if (AirwallexTestConfig.ClientId == null)
			Assert.Ignore("Needs the sandbox API key.");

		var response = await client.Balances.ListCurrentAsync();

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error, Is.Not.Null);
	}
}
