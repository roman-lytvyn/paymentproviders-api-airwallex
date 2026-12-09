namespace PaymentProviders.Api.Airwallex;

/// <summary>Headers of a single call.</summary>
public class AirwallexRequestOptions
{
	/// <summary>The id of a connected account (<c>x-on-behalf-of</c>): the call is made on behalf of that account.</summary>
	public string? OnBehalfOf { get; set; }

	/// <summary>The <c>x-jwt-oauth-client-id</c> header of the operations that take it.</summary>
	public string? JwtOAuthClientId { get; set; }

	/// <summary>The <c>x-jwt-type</c> header of the operations that take it.</summary>
	public string? JwtType { get; set; }

	/// <summary>The API version for this call (<c>x-api-version</c>); replaces <see cref="AirwallexApiSettings.ApiVersion"/>.</summary>
	public string? ApiVersion { get; set; }
}
