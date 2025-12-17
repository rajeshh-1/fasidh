using System;
using System.Collections.Generic;
using Axie;

namespace Home.Rewards
{
	// Token: 0x02000140 RID: 320
	public class AxieCheckinResponseData : ResponseData
	{
		// Token: 0x04000503 RID: 1283
		public List<int> eventIds = new List<int>();

		// Token: 0x04000504 RID: 1284
		public Dictionary<int, List<GameAPIService.AxieCheckinData>> dict = new Dictionary<int, List<GameAPIService.AxieCheckinData>>();
	}
}
