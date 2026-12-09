using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Airwallex;

/// <summary>The error Airwallex returned.</summary>
public class AirwallexError
{
	/// <summary>The code of the error, for example <c>validation_error</c> or <c>resource_not_found</c>.</summary>
	public string? Code { get; set; }

	/// <summary>The description of the error.</summary>
	public string? Message { get; set; }

	/// <summary>The field of the request that caused the error.</summary>
	public string? Source { get; set; }

	/// <summary>Further information about the error, when Airwallex sent any.</summary>
	public dynamic? Details { get; set; }

	public override string ToString() => string.Join(" ",
		new[] { Code, Source, Message }.Where(text => !string.IsNullOrEmpty(text)));
}
