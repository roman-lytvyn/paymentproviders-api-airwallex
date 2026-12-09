namespace PaymentProviders.Api.Airwallex.UnitTests;

public static class TestClient
{
	public static AirwallexApiClient Client(this StubHandler stub) =>
		new(new AirwallexApiSettings { ClientId = "client-1", ApiKey = "key-1" }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.ToString(), Does.StartWith("Bearer token-"));
		Assert.That(request.RequestUri!.Host, Is.AnyOf("api.sandbox.airwallex.com", "files.sandbox.airwallex.com"));
	}
}
