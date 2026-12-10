using System.Reflection;
using PaymentProviders.Api.Airwallex.Webhooks;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>
/// The event names of <see cref="AirwallexEventName"/> no test can have delivered, each with the reason. The events that
/// creating and changing customers cause are delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The event names the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[]
	{
		AirwallexEventName.CustomerCreated, AirwallexEventName.CustomerUpdated
	};

	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();
		foreach (var name in LibraryNames().Except(Delivered))
			reasons[name] = Reason(name);
		return reasons;
	}

	private static string Reason(string name)
	{
		if (name.StartsWith("payment_", StringComparison.Ordinal) || name.StartsWith("checkout_session.", StringComparison.Ordinal)
			|| name.StartsWith("refund.", StringComparison.Ordinal) || name.StartsWith("billing_", StringComparison.Ordinal))
			return "Follows a payment that a shopper makes; Payment Acceptance is not enabled for the sandbox account.";
		if (name.StartsWith("payout.", StringComparison.Ordinal) || name.StartsWith("beneficiary.", StringComparison.Ordinal))
			return "Follows a payout; Payouts are not enabled for the sandbox account.";
		if (name.StartsWith("account", StringComparison.Ordinal) || name.StartsWith("global_account.", StringComparison.Ordinal)
			|| name.StartsWith("deposit.", StringComparison.Ordinal) || name.StartsWith("balance.", StringComparison.Ordinal))
			return "Follows a change of an account or a real money movement, which the sandbox API cannot cause.";
		return "Follows a change that no API call of the tests can cause in the sandbox.";
	}

	/// <summary>Every event name constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryNames() =>
		typeof(AirwallexEventName).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
