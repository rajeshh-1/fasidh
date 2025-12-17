using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Core
{
	// Token: 0x020013A5 RID: 5029
	public class Vector2Converter : JsonConverter<Vector2>
	{
		// Token: 0x06009106 RID: 37126 RVA: 0x0015B7DD File Offset: 0x001599DD
		public override void WriteJson(JsonWriter writer, Vector2 value, JsonSerializer serializer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("x");
			writer.WriteValue(value.x);
			writer.WritePropertyName("y");
			writer.WriteValue(value.y);
			writer.WriteEndObject();
		}

		// Token: 0x06009107 RID: 37127 RVA: 0x0015B819 File Offset: 0x00159A19
		public override Vector2 ReadJson(JsonReader reader, Type objectType, Vector2 existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			return JsonConvert.DeserializeObject<Vector2>(serializer.Deserialize(reader).ToString());
		}
	}
}
