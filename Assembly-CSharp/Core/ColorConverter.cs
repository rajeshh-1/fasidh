using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Core
{
	// Token: 0x020013A3 RID: 5027
	public class ColorConverter : JsonConverter<Color>
	{
		// Token: 0x06009100 RID: 37120 RVA: 0x0013688E File Offset: 0x00134A8E
		public override void WriteJson(JsonWriter writer, Color value, JsonSerializer serializer)
		{
			writer.WriteValue("#" + ColorUtility.ToHtmlStringRGBA(value));
		}

		// Token: 0x06009101 RID: 37121 RVA: 0x0015B71C File Offset: 0x0015991C
		public override Color ReadJson(JsonReader reader, Type objectType, Color existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			Debug.Log(reader.Value);
			Color result;
			ColorUtility.TryParseHtmlString(reader.Value.ToString(), out result);
			return result;
		}
	}
}
