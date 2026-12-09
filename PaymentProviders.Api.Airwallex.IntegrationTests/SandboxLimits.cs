namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>Endpoints no test can call successfully in the sandbox as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = new Dictionary<string, string>
	{
		["POST /api/v1/pa/payment_links/create"] = "Payment Acceptance is not enabled for the sandbox account (400 configuration_error).",
		["POST /api/v1/pa/payment_links/{id}/activate"] = "Payment Acceptance is not enabled for the sandbox account (400 configuration_error).",
		["POST /api/v1/pa/payment_links/{id}/deactivate"] = "Payment Acceptance is not enabled for the sandbox account (400 configuration_error).",
		["POST /api/v1/pa/payment_links/{id}/notify_shopper"] = "Payment Acceptance is not enabled for the sandbox account (400 configuration_error).",
		["POST /api/v1/pa/payment_links/{id}/update"] = "Payment Acceptance is not enabled for the sandbox account (400 configuration_error).",
		["GET /api/v1/pa/payment_links/{id}"] = "Payment Acceptance is not enabled for the sandbox account (400 configuration_error).",
		["POST /api/v1/beneficiaries/create"] = "Payouts are not enabled for the sandbox account (400 beneficiary_type_unsupported / capability_not_supported).",
		["POST /api/v1/beneficiaries/{id}/update"] = "Payouts are not enabled for the sandbox account (400 beneficiary_type_unsupported / capability_not_supported).",
		["POST /api/v1/accounting/accounting_fields/{id}/update"] = "The sandbox answers 400 \"Malformed request body\" to every body, also to a hand-made request.",
		["POST /api/v1/accounting/tax_codes/{id}/update"] = "The sandbox answers 400 \"Malformed request body\" to every body, also to a hand-made request.",
	};

	/// <summary>Endpoints that can be refused for lack of data, such as an object that only exists after a real payment.</summary>
	public static IReadOnlyDictionary<string, string> DependingOnData { get; } = new Dictionary<string, string>
	{
	};
}
