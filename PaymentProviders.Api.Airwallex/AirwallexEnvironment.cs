namespace PaymentProviders.Api.Airwallex;

/// <summary>The Airwallex environment a client talks to.</summary>
public enum AirwallexEnvironment
{
	/// <summary>The sandbox: <c>api.sandbox.airwallex.com</c>.</summary>
	Sandbox,

	/// <summary>The production environment: <c>api.airwallex.com</c>.</summary>
	Production
}
