using System.Collections;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Airwallex.Transport;

/// <summary>
/// Reads a page of results (an object with an <c>items</c> list) from the page itself or from a bare JSON array of the
/// items, which some list operations answer with.
/// </summary>
internal sealed class ItemsPageConverter : JsonConverter
{
	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType) => ItemsProperty(objectType) != null;

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		var token = JToken.Load(reader);
		if (token.Type == JTokenType.Null)
			return null;

		var page = Activator.CreateInstance(objectType)!;
		if (token is JArray items)
			ItemsProperty(objectType)!.SetValue(page, items.ToObject(ItemsProperty(objectType)!.PropertyType, serializer));
		else
			using (var inner = token.CreateReader())
				serializer.Populate(inner, page);
		return page;
	}

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) => throw new NotSupportedException();

	private static PropertyInfo? ItemsProperty(Type type)
	{
		if (!type.IsClass || type == typeof(string) || typeof(IEnumerable).IsAssignableFrom(type) || type.GetConstructor(Type.EmptyTypes) == null)
			return null;

		var property = type.GetProperty("Items", BindingFlags.Public | BindingFlags.Instance);
		return property?.GetCustomAttribute<JsonPropertyAttribute>()?.PropertyName == "items" && typeof(IList).IsAssignableFrom(property.PropertyType) && property.CanWrite
			? property
			: null;
	}
}
