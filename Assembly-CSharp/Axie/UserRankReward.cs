using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x0200110F RID: 4367
	public class UserRankReward : IIdentifiable
	{
		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x06008474 RID: 33908 RVA: 0x00131C55 File Offset: 0x0012FE55
		[JsonIgnore]
		public string Id
		{
			get
			{
				return string.Format("{0}{1}", this.rank, this.tier);
			}
		}

		// Token: 0x04003E08 RID: 15880
		public SeasonRank rank;

		// Token: 0x04003E09 RID: 15881
		public int tier;

		// Token: 0x04003E0A RID: 15882
		[JsonProperty("isFreeRewardClaimed")]
		public bool isClaimed;
	}
}
