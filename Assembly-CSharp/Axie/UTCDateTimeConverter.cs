using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Axie
{
	// Token: 0x02001174 RID: 4468
	public class UTCDateTimeConverter : DateTimeConverterBase
	{
		// Token: 0x06008625 RID: 34341 RVA: 0x00136BFC File Offset: 0x00134DFC
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return DateTimeOffset.FromUnixTimeSeconds(serializer.Deserialize<long>(reader)).UtcDateTime;
		}

		// Token: 0x06008626 RID: 34342 RVA: 0x00136C23 File Offset: 0x00134E23
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			writer.WriteValue(value.ToString());
		}
	}
}
