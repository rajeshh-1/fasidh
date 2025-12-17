using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Core
{
	// Token: 0x020013DB RID: 5083
	public static class L10NUtility
	{
		// Token: 0x060091F0 RID: 37360 RVA: 0x0015DBDC File Offset: 0x0015BDDC
		public static L10NData Parse(Dictionary<string, byte[]> data)
		{
			L10NData result;
			using (MemoryStream memoryStream = new MemoryStream(data["localizations/localized_data.json"]))
			{
				using (StreamReader streamReader = new StreamReader(memoryStream))
				{
					using (JsonTextReader jsonTextReader = new JsonTextReader(streamReader))
					{
						result = new JsonSerializer().Deserialize<L10NData>(jsonTextReader);
					}
				}
			}
			return result;
		}
	}
}
