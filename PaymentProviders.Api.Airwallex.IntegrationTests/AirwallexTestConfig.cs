namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>The sandbox API key, from <c>AIRWALLEX_CLIENT_ID</c> and <c>AIRWALLEX_API_KEY</c>.</summary>
public static class AirwallexTestConfig
{
	public static string? ClientId { get; } = Read("AIRWALLEX_CLIENT_ID");

	public static string? ApiKey { get; } = Read("AIRWALLEX_API_KEY");

	private static string? Read(string name)
	{
		var value = Environment.GetEnvironmentVariable(name);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}
}
