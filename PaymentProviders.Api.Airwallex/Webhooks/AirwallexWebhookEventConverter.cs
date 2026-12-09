using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Webhooks;

/// <summary>
/// Reads a webhook body and puts the <c>data.object</c> into the property of the entity named by the event name
/// (<c>payment_intent.succeeded</c> fills <see cref="AirwallexWebhookEvent.PaymentIntent"/>). An object of another event type,
/// or one that does not fit the model, is kept in <see cref="AirwallexWebhookEvent.Other"/>.
/// </summary>
internal sealed class AirwallexWebhookEventConverter : JsonConverter<AirwallexWebhookEvent>
{
	public override bool CanWrite => false;

	public override AirwallexWebhookEvent? ReadJson(JsonReader reader, Type objectType, AirwallexWebhookEvent? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		var body = JObject.Load(reader);
		var result = new AirwallexWebhookEvent
		{
			Id = body.Value<string>("id"),
			Name = body.Value<string>("name"),
			AccountId = body.Value<string>("account_id"),
			OrgId = body.Value<string>("org_id"),
			CreatedAt = body.Value<string>("created_at"),
			Version = body.Value<string>("version"),
		};

		if (body["data"]?["object"] is { } obj && !ReadEntity(result, obj))
			result.Other = obj.ToObject<Dictionary<string, dynamic>>();
		return result;
	}

	private static bool ReadEntity(AirwallexWebhookEvent result, JToken obj)
	{
		var name = result.Name ?? "";
		return name.StartsWith("payment_intent.", StringComparison.Ordinal) && Try<PaymentIntentSingle>(obj, v => result.PaymentIntent = v)
			|| name.StartsWith("payment_attempt.", StringComparison.Ordinal) && Try<PaymentAttempt>(obj, v => result.PaymentAttempt = v)
			|| name.StartsWith("refund.", StringComparison.Ordinal) && Try<Refund>(obj, v => result.Refund = v)
			|| name.StartsWith("payment_dispute.", StringComparison.Ordinal) && Try<PaymentDispute>(obj, v => result.PaymentDispute = v)
			|| name.StartsWith("payment_consent.", StringComparison.Ordinal) && Try<PaymentConsent>(obj, v => result.PaymentConsent = v)
			|| name.StartsWith("payment_link.", StringComparison.Ordinal) && Try<PaymentLink>(obj, v => result.PaymentLink = v)
			|| name.StartsWith("payout.transfer.", StringComparison.Ordinal) && Try<Transfer>(obj, v => result.Transfer = v)
			|| name.StartsWith("conversion.", StringComparison.Ordinal) && Try<Conversion>(obj, v => result.Conversion = v)
			|| name.StartsWith("customer.", StringComparison.Ordinal) && Try<Customer>(obj, v => result.Customer = v);
	}

	private static bool Try<T>(JToken obj, Action<T?> assign)
	{
		try
		{
			assign(obj.ToObject<T>(JsonSerializer.Create(AirwallexTransport.JsonSettings)));
			return true;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	public override void WriteJson(JsonWriter writer, AirwallexWebhookEvent? value, JsonSerializer serializer) =>
		throw new NotSupportedException();
}
