using System.Text.Json;
using System.Text.Json.Serialization;

namespace EBANX.Shared.JsonPolymorphism;
public class JsonPolymorphicConverter<TBase> : JsonConverter<TBase> where TBase : class
{
	private static readonly Dictionary<string, Type> _discriminatorMap = BuildDiscriminatorMap();

	private static Dictionary<string, Type> BuildDiscriminatorMap()
	{
		var map = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

		var attributes = typeof(TBase).GetCustomAttributes(typeof(JsonDerivedTypeAttribute), true)
			.Cast<JsonDerivedTypeAttribute>();

		foreach (var attr in attributes)
		{
			map[attr.Discriminator] = attr.DerivedType;
		}

		return map;
	}

	private static JsonSerializerOptions CreateCleanOptions(JsonSerializerOptions options)
	{
		var cleanOptions = new JsonSerializerOptions(options);
		var thisConverter = cleanOptions.Converters.FirstOrDefault(c => c is JsonPolymorphicConverter<TBase>);
		if (thisConverter != null)
		{
			cleanOptions.Converters.Remove(thisConverter);
		}
		return cleanOptions;
	}

	public override TBase? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		var cleanOptions = CreateCleanOptions(options);

		var cloneReader = reader;
		using var doc = JsonDocument.ParseValue(ref cloneReader);

		var root = doc.RootElement;
		var typePropertyName = options.PropertyNamingPolicy?.ConvertName("Type") ?? "Type";

		Type targetType = typeof(TBase);

		if (root.TryGetProperty(typePropertyName, out var typeProp))
		{
			var typeValue = typeProp.GetString();

			if (typeValue != null && _discriminatorMap.TryGetValue(typeValue, out var derivedType))
			{
				targetType = derivedType;
			}
		}

		var json = root.GetRawText();
		var result = (TBase?)JsonSerializer.Deserialize(json, targetType, cleanOptions);

		reader = cloneReader;
		return result;
	}

	public override void Write(Utf8JsonWriter writer, TBase value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, (object)value!, options);
	}
}
