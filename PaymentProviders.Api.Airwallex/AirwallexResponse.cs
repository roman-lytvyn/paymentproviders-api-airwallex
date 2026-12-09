using System.Net;

namespace PaymentProviders.Api.Airwallex;

/// <summary>The outcome of one Airwallex call. API errors are returned here, not thrown.</summary>
public partial class AirwallexResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Airwallex returned, when the call failed.</summary>
	public AirwallexError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
