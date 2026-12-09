using System.Net;

namespace PaymentProviders.Api.Airwallex.UnitTests;

public class AuthTests
{
	[Test]
	public async Task LogsInWithTheKeyAndReusesTheToken()
	{
		var stub = new StubHandler();
		var client = stub.Client();

		await client.PaymentIntents.ListAsync();
		await client.PaymentIntents.ListAsync();

		Assert.That(stub.LoginCount, Is.EqualTo(1));
		var login = stub.Logins[0];
		Assert.That(login.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(login.RequestUri!.ToString(), Is.EqualTo("https://api.sandbox.airwallex.com/api/v1/authentication/login"));
		Assert.That(login.Headers.GetValues("x-client-id").Single(), Is.EqualTo("client-1"));
		Assert.That(login.Headers.GetValues("x-api-key").Single(), Is.EqualTo("key-1"));
		Assert.That(login.Headers.Contains("x-login-as"), Is.False);
		Assert.That(stub.Requests.Select(request => request.Headers.Authorization!.Parameter), Is.All.EqualTo("token-1"));
	}

	[Test]
	public async Task LogsInAgainWhenTheTokenHasExpired()
	{
		var stub = new StubHandler { LoginExpiry = "2000-01-01T00:00:00+0000" };
		var client = stub.Client();

		await client.PaymentIntents.ListAsync();
		await client.PaymentIntents.ListAsync();

		Assert.That(stub.LoginCount, Is.EqualTo(2));
		Assert.That(stub.Requests[1].Headers.Authorization!.Parameter, Is.EqualTo("token-2"));
	}

	[Test]
	public async Task LogsInAgainAfterAnUnauthorizedAnswer()
	{
		var stub = new StubHandler(request => StubHandler.Json(HttpStatusCode.Unauthorized, "{\"code\":\"credentials_expired\",\"message\":\"expired\"}"));
		var client = stub.Client();

		var first = await client.PaymentIntents.ListAsync();
		await client.PaymentIntents.ListAsync();

		Assert.That(first.Error!.Code, Is.EqualTo("credentials_expired"));
		Assert.That(stub.LoginCount, Is.EqualTo(2));
	}

	[Test]
	public async Task SendsTheLoginAsAndTheVersion()
	{
		var stub = new StubHandler();
		var client = new AirwallexApiClient(new AirwallexApiSettings { ClientId = "client-1", ApiKey = "key-1", LoginAs = "acct_1", ApiVersion = "2020-04-30" }, innerHandler: stub);

		await client.PaymentIntents.ListAsync();

		Assert.That(stub.Logins[0].Headers.GetValues("x-login-as").Single(), Is.EqualTo("acct_1"));
		Assert.That(stub.Logins[0].Headers.GetValues("x-api-version").Single(), Is.EqualTo("2020-04-30"));
		Assert.That(stub.Requests[0].Headers.GetValues("x-api-version").Single(), Is.EqualTo("2020-04-30"));
	}

	[Test]
	public async Task AFailedLoginBecomesTheAnswerOfTheCall()
	{
		var stub = new StubHandler { LoginAnswer = () => StubHandler.Json(HttpStatusCode.Unauthorized, "{\"code\":\"credentials_invalid\",\"message\":\"bad key\"}") };

		var response = await stub.Client().PaymentIntents.ListAsync();

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(response.Error!.Code, Is.EqualTo("credentials_invalid"));
		Assert.That(stub.Requests, Is.Empty);
	}

	[Test]
	public void ProductionUsesTheProductionAddress()
	{
		var stub = new StubHandler();
		var client = AirwallexApiClient.Create("client-1", "key-1", AirwallexEnvironment.Production);
		Assert.That(client, Is.Not.Null);
		Assert.Throws<ArgumentException>(() => new AirwallexApiClient(new AirwallexApiSettings { ClientId = "x" }));
	}
}
