using Newtonsoft.Json;
using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.Webhooks;

/// <summary>The body of a webhook: the event that happened. The same event may be delivered more than once; the <see cref="Id"/> tells them apart.</summary>
[JsonConverter(typeof(AirwallexWebhookEventConverter))]
public class AirwallexWebhookEvent
{
	/// <summary>The id of the event.</summary>
	[JsonProperty("id")]
	public string? Id { get; internal set; }

	/// <summary>The type of the event, for example <c>payment_attempt.authorized</c>.</summary>
	/// <seealso cref="AirwallexEventName"/>
	[JsonProperty("name")]
	public string? Name { get; internal set; }

	/// <summary>The account the event belongs to; empty for events of an organization.</summary>
	[JsonProperty("account_id")]
	public string? AccountId { get; internal set; }

	/// <summary>The organization the event belongs to; empty for events of an account.</summary>
	[JsonProperty("org_id")]
	public string? OrgId { get; internal set; }

	/// <summary>When the event was created, as text.</summary>
	[JsonProperty("created_at")]
	public string? CreatedAt { get; internal set; }

	/// <summary>The API version of the webhook subscription, which decides the content of <see cref="Data"/>.</summary>
	[JsonProperty("version")]
	public string? Version { get; internal set; }

	/// <summary>Set for <c>payment_intent.*</c> events.</summary>
	[JsonIgnore]
	public PaymentIntentSingle? PaymentIntent { get; internal set; }

	/// <summary>Set for <c>payment_attempt.*</c> events.</summary>
	[JsonIgnore]
	public PaymentAttempt? PaymentAttempt { get; internal set; }

	/// <summary>Set for <c>refund.*</c> events.</summary>
	[JsonIgnore]
	public Refund? Refund { get; internal set; }

	/// <summary>Set for <c>payment_dispute.*</c> events.</summary>
	[JsonIgnore]
	public PaymentDispute? PaymentDispute { get; internal set; }

	/// <summary>Set for <c>payment_consent.*</c> events.</summary>
	[JsonIgnore]
	public PaymentConsent? PaymentConsent { get; internal set; }

	/// <summary>Set for <c>payment_link.*</c> events.</summary>
	[JsonIgnore]
	public PaymentLink? PaymentLink { get; internal set; }

	/// <summary>Set for <c>payout.transfer.*</c> events.</summary>
	[JsonIgnore]
	public Transfer? Transfer { get; internal set; }

	/// <summary>Set for <c>conversion.*</c> events.</summary>
	[JsonIgnore]
	public Conversion? Conversion { get; internal set; }

	/// <summary>Set for <c>customer.*</c> events.</summary>
	[JsonIgnore]
	public Customer? Customer { get; internal set; }

	/// <summary>Set when the event is of another type, or its object does not fit the typed model.</summary>
	[JsonIgnore]
	public Dictionary<string, dynamic>? Other { get; internal set; }
}
