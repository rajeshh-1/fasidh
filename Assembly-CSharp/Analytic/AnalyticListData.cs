using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Analytic
{
	// Token: 0x0200019A RID: 410
	[Serializable]
	public class AnalyticListData
	{
		// Token: 0x06000A84 RID: 2692 RVA: 0x0001E3A8 File Offset: 0x0001C5A8
		public AnalyticListData(string savePath)
		{
			this.savePath = savePath;
			this.listEventDatas = new List<AnalyticEvent>();
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0001E3CD File Offset: 0x0001C5CD
		public void SaveToDevice()
		{
			File.WriteAllText(Path.Combine(Application.persistentDataPath, this.savePath), JsonConvert.SerializeObject(this, AnalyticServerAPI.serializerSettings));
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0001E3F0 File Offset: 0x0001C5F0
		public static AnalyticListData LoadFromDevice()
		{
			try
			{
				AnalyticListData analyticListData = JsonConvert.DeserializeObject<AnalyticListData>(File.ReadAllText(Path.Combine(Application.persistentDataPath, AnalyticListData.analyticListData)), AnalyticServerAPI.serializerSettings);
				if (analyticListData != null && analyticListData.listEventDatas != null)
				{
					return analyticListData;
				}
			}
			catch (Exception)
			{
			}
			return new AnalyticListData(AnalyticListData.analyticListData);
		}

		// Token: 0x04000678 RID: 1656
		public static string analyticListData = "analytic_data.json";

		// Token: 0x04000679 RID: 1657
		public string savePath;

		// Token: 0x0400067A RID: 1658
		public List<AnalyticEvent> listEventDatas = new List<AnalyticEvent>();
	}
}
