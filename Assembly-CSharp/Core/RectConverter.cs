using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Core
{
	// Token: 0x020013A4 RID: 5028
	public class RectConverter : JsonConverter<Rect>
	{
		// Token: 0x06009103 RID: 37123 RVA: 0x0015B748 File Offset: 0x00159948
		public override void WriteJson(JsonWriter writer, Rect value, JsonSerializer serializer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("x");
			writer.WriteValue(value.x);
			writer.WritePropertyName("y");
			writer.WriteValue(value.y);
			writer.WritePropertyName("width");
			writer.WriteValue(value.width);
			writer.WritePropertyName("height");
			writer.WriteValue(value.height);
			writer.WriteEndObject();
		}

		// Token: 0x06009104 RID: 37124 RVA: 0x0015B7C1 File Offset: 0x001599C1
		public override Rect ReadJson(JsonReader reader, Type objectType, Rect existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			return JsonConvert.DeserializeObject<Rect>(serializer.Deserialize(reader).ToString());
		}
	}
}
