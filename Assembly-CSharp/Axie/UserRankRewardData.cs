using System;

namespace Axie
{
	// Token: 0x02001110 RID: 4368
	public class UserRankRewardData : DataDict<UserRankReward>
	{
		// Token: 0x06008476 RID: 33910 RVA: 0x00131C77 File Offset: 0x0012FE77
		public UserRankReward Get(SeasonRank rank, int tier)
		{
			return base.Get(string.Format("{0}{1}", rank, tier));
		}
	}
}
