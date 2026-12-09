namespace PaymentProviders.Api.Airwallex;

/// <summary>The outcome of a Airwallex call that answers with a body.</summary>
public class AirwallexResponse<T> : AirwallexResponse
{
	/// <summary>The parsed body of a successful call; empty when Airwallex answered without one.</summary>
	public T? Value { get; set; }
}
