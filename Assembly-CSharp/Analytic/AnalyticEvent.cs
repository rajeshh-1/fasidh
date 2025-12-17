using System;
using Axie;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Analytic
{
	// Token: 0x02000196 RID: 406
	[Serializable]
	public class AnalyticEvent
	{
		// Token: 0x06000A7F RID: 2687 RVA: 0x0001E308 File Offset: 0x0001C508
		public AnalyticEvent(EventTypes type, object data)
		{
			this.type = type;
			this.data = JObject.Parse(JsonConvert.SerializeObject(data));
			if (type - EventTypes.identify > 1 && type == EventTypes.track)
			{
				JObject jobject = this.data;
				if (jobject["action"] == null)
				{
					jobject["action"] = this.data["event"];
				}
			}
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0001E370 File Offset: 0x0001C570
		public void MergeData(object otherData)
		{
			JObject jobject = JObject.Parse(JsonConvert.SerializeObject(this.data));
			JObject content = JObject.Parse(JsonConvert.SerializeObject(otherData));
			jobject.Merge(content);
			this.data = jobject;
		}

		// Token: 0x04000671 RID: 1649
		public EventTypes type;

		// Token: 0x04000672 RID: 1650
		public JObject data;
	}
}
