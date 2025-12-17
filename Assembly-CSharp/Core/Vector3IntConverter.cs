using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Core
{
	// Token: 0x020013A8 RID: 5032
	public class Vector3IntConverter : JsonConverter<Vector3Int>
	{
		// Token: 0x0600910F RID: 37135 RVA: 0x0015B90C File Offset: 0x00159B0C
		public override void WriteJson(JsonWriter writer, Vector3Int value, JsonSerializer serializer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("x");
			writer.WriteValue(value.x);
			writer.WritePropertyName("y");
			writer.WriteValue(value.y);
			writer.WritePropertyName("z");
			writer.WriteValue(value.z);
			writer.WriteEndObject();
		}

		// Token: 0x06009110 RID: 37136 RVA: 0x0015B96D File Offset: 0x00159B6D
		public override Vector3Int ReadJson(JsonReader reader, Type objectType, Vector3Int existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			return JsonConvert.DeserializeObject<Vector3Int>(serializer.Deserialize(reader).ToString());
		}
	}
}
