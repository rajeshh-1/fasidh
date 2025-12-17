using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Core
{
	// Token: 0x020013A9 RID: 5033
	public class Vector4Converter : JsonConverter<Vector4>
	{
		// Token: 0x06009112 RID: 37138 RVA: 0x0015B98C File Offset: 0x00159B8C
		public override void WriteJson(JsonWriter writer, Vector4 value, JsonSerializer serializer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("x");
			writer.WriteValue(value.x);
			writer.WritePropertyName("y");
			writer.WriteValue(value.y);
			writer.WritePropertyName("z");
			writer.WriteValue(value.z);
			writer.WritePropertyName("w");
			writer.WriteValue(value.w);
			writer.WriteEndObject();
		}

		// Token: 0x06009113 RID: 37139 RVA: 0x0015BA01 File Offset: 0x00159C01
		public override Vector4 ReadJson(JsonReader reader, Type objectType, Vector4 existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			return JsonConvert.DeserializeObject<Vector4>(serializer.Deserialize(reader).ToString());
		}
	}
}
