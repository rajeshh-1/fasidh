using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Core
{
	// Token: 0x020013A6 RID: 5030
	public class Vector2IntConverter : JsonConverter<Vector2Int>
	{
		// Token: 0x06009109 RID: 37129 RVA: 0x0015B835 File Offset: 0x00159A35
		public override void WriteJson(JsonWriter writer, Vector2Int value, JsonSerializer serializer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("x");
			writer.WriteValue(value.x);
			writer.WritePropertyName("y");
			writer.WriteValue(value.y);
			writer.WriteEndObject();
		}

		// Token: 0x0600910A RID: 37130 RVA: 0x0015B873 File Offset: 0x00159A73
		public override Vector2Int ReadJson(JsonReader reader, Type objectType, Vector2Int existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			return JsonConvert.DeserializeObject<Vector2Int>(serializer.Deserialize(reader).ToString());
		}
	}
}
