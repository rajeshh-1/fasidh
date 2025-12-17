using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Core
{
	// Token: 0x020013A7 RID: 5031
	public class Vector3Converter : JsonConverter<Vector3>
	{
		// Token: 0x0600910C RID: 37132 RVA: 0x0015B890 File Offset: 0x00159A90
		public override void WriteJson(JsonWriter writer, Vector3 value, JsonSerializer serializer)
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

		// Token: 0x0600910D RID: 37133 RVA: 0x0015B8EE File Offset: 0x00159AEE
		public override Vector3 ReadJson(JsonReader reader, Type objectType, Vector3 existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			return JsonConvert.DeserializeObject<Vector3>(serializer.Deserialize(reader).ToString());
		}
	}
}
