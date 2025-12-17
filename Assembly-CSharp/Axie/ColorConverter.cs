using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001171 RID: 4465
	public class ColorConverter : JsonConverter<Color>
	{
		// Token: 0x06008618 RID: 34328 RVA: 0x0013688E File Offset: 0x00134A8E
		public override void WriteJson(JsonWriter writer, Color value, JsonSerializer serializer)
		{
			writer.WriteValue("#" + ColorUtility.ToHtmlStringRGBA(value));
		}

		// Token: 0x06008619 RID: 34329 RVA: 0x001368A8 File Offset: 0x00134AA8
		public override Color ReadJson(JsonReader reader, Type objectType, Color existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			Color result;
			ColorUtility.TryParseHtmlString(reader.Value.ToString(), out result);
			return result;
		}
	}
}
