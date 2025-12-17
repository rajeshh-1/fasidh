using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E01 RID: 3585
	public class CollectibleRewardInfos : DataList<CollectibleRewardInfo>
	{
		// Token: 0x040033C1 RID: 13249
		public string url;

		// Token: 0x040033C2 RID: 13250
		[JsonProperty("endTime")]
		public int endTimeSeconds;
	}
}
