using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E83 RID: 3715
	public class VstarRankInfo : IIdentifiable, IRankRef
	{
		// Token: 0x1700156E RID: 5486
		// (get) Token: 0x060079B2 RID: 31154 RVA: 0x0010E4EC File Offset: 0x0010C6EC
		[JsonIgnore]
		public string Id
		{
			get
			{
				return string.Format("{0}{1}", this.rank, this.tier);
			}
		}

		// Token: 0x1700156F RID: 5487
		// (get) Token: 0x060079B3 RID: 31155 RVA: 0x0010E50E File Offset: 0x0010C70E
		[JsonIgnore]
		public SeasonRank Rank
		{
			get
			{
				return this.rank;
			}
		}

		// Token: 0x17001570 RID: 5488
		// (get) Token: 0x060079B4 RID: 31156 RVA: 0x0010E516 File Offset: 0x0010C716
		[JsonIgnore]
		public int Tier
		{
			get
			{
				return this.tier;
			}
		}

		// Token: 0x0400356D RID: 13677
		public string image;

		// Token: 0x0400356E RID: 13678
		public int requiredToNext;

		// Token: 0x0400356F RID: 13679
		public int vstar;

		// Token: 0x04003570 RID: 13680
		public SeasonRank rank;

		// Token: 0x04003571 RID: 13681
		public int tier;
	}
}
