using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace Core
{
	// Token: 0x020013B0 RID: 5040
	public class DataSerializer
	{
		// Token: 0x0600912B RID: 37163 RVA: 0x0015BBDD File Offset: 0x00159DDD
		public DataSerializer()
		{
			this._serializer = JsonSerializer.Create(DataSerializer._settings);
			this._sb = new StringBuilder(1024);
		}

		// Token: 0x0600912C RID: 37164 RVA: 0x0015BC08 File Offset: 0x00159E08
		public string Serialize(Data data)
		{
			this._sb.Length = 0;
			string result;
			using (JsonTextWriter jsonTextWriter = new JsonTextWriter(new StringWriter(this._sb)))
			{
				this._serializer.Serialize(jsonTextWriter, data, typeof(Data));
				result = this._sb.ToString();
			}
			return result;
		}

		// Token: 0x0600912D RID: 37165 RVA: 0x0015BC74 File Offset: 0x00159E74
		public Data Deserialize(string json)
		{
			Data result;
			using (StringReader stringReader = new StringReader(json))
			{
				result = (this._serializer.Deserialize(stringReader, typeof(Data)) as Data);
			}
			return result;
		}

		// Token: 0x040046A0 RID: 18080
		private static JsonSerializerSettings _settings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.Auto,
			TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple,
			SerializationBinder = new JsonTypeBinder(),
			Converters = new List<JsonConverter>
			{
				new Vector2Converter(),
				new Vector3Converter(),
				new Vector4Converter(),
				new Vector2IntConverter(),
				new Vector3IntConverter(),
				new ColorConverter(),
				new RectConverter()
			}
		};

		// Token: 0x040046A1 RID: 18081
		private JsonSerializer _serializer;

		// Token: 0x040046A2 RID: 18082
		private StringBuilder _sb;
	}
}
