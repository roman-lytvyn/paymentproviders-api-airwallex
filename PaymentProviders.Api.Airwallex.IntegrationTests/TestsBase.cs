using System.Net;
using System.Text.RegularExpressions;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

[NonParallelizable]
public abstract class TestsBase
{
	private static AirwallexApiClient? _client;

	/// <summary>A sandbox client with the configured API key; every request goes through <see cref="EndpointRecorder"/>.</summary>
	protected internal static AirwallexApiClient Client
	{
		get
		{
			if (AirwallexTestConfig.ClientId == null || AirwallexTestConfig.ApiKey == null)
				Assert.Ignore("Set AIRWALLEX_CLIENT_ID and AIRWALLEX_API_KEY to a sandbox API key to run the integration tests.");
			return _client ??= new AirwallexApiClient(
				new AirwallexApiSettings { ClientId = AirwallexTestConfig.ClientId!, ApiKey = AirwallexTestConfig.ApiKey!, Environment = AirwallexEnvironment.Sandbox },
				innerHandler: new EndpointRecorder());
		}
	}

	protected internal static T Ok<T>(T response) where T : AirwallexResponse
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		return response;
	}

	/// <summary>Repeats a read that answers 404 while a just created resource is not yet visible, and returns the first other answer.</summary>
	protected internal static async Task<T> WhenVisibleAsync<T>(Func<Task<T>> read) where T : AirwallexResponse
	{
		var response = await read();
		for (var attempt = 0; attempt < 6 && response.StatusCode == HttpStatusCode.NotFound; attempt++)
		{
			await Task.Delay(TimeSpan.FromSeconds(3));
			response = await read();
		}
		return response;
	}

	/// <summary>Fails the test unless Airwallex refused the call with one of these statuses.</summary>
	protected internal static void Refused(AirwallexResponse response, params HttpStatusCode[] statuses)
	{
		Assert.That(statuses, Does.Contain(response.StatusCode), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>A value no other run has used.</summary>
	protected internal static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid().ToString("N")[..12]}";

	/// <summary>A request id, which makes a create call safe to repeat.</summary>
	protected internal static string RequestId() => Guid.NewGuid().ToString();

	protected internal static string Email() => $"jane.doe+{Guid.NewGuid():N}@example.com";

	/// <summary>What Airwallex said about a call, for failure messages, without addresses.</summary>
	protected internal static string Describe(AirwallexResponse response)
	{
		if (response.Error == null)
			return $"{(int)response.StatusCode} (no error)";
		var error = response.Error;
		var text = string.Join(" ", new[] { error.Code, error.Source, error.Message }.Where(part => !string.IsNullOrEmpty(part)));
		return Regex.Replace($"{(int)response.StatusCode} {text}", @"https?://\S+|[^\s@]+@[^\s@]+", "***");
	}

	/// <summary>For calls whose outcome depends on what the sandbox account has: carried out, or refused for a reason of its own.</summary>
	protected internal static void Answered(AirwallexResponse response)
	{
		TestContext.Out.WriteLine(Describe(response));
		if (!response.IsSuccess)
			Refused(response, HttpStatusCode.BadRequest, HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden, HttpStatusCode.NotFound, HttpStatusCode.Conflict);
	}
}
