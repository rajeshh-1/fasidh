using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DD4 RID: 3540
	public class AfkRewardInfo : IIdentifiable
	{
		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x0600787C RID: 30844 RVA: 0x0010D3E3 File Offset: 0x0010B5E3
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x0400331D RID: 13085
		public string itemId;

		// Token: 0x0400331E RID: 13086
		public int minStar;

		// Token: 0x0400331F RID: 13087
		public int maxStar;

		// Token: 0x04003320 RID: 13088
		public double baseValue = 1.0;

		// Token: 0x04003321 RID: 13089
		public int interval;
	}
}
