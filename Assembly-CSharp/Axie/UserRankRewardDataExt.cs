using System;
using AxieCore.Singleton;
using Core;

namespace Axie
{
	// Token: 0x02001111 RID: 4369
	public static class UserRankRewardDataExt
	{
		// Token: 0x06008478 RID: 33912 RVA: 0x00131CA0 File Offset: 0x0012FEA0
		public static bool CanClaimReward(this UserRankRewardData data)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			SeasonInfo currentSeason = UnitySingleton<SeasonService>.instance.GetCurrentSeason();
			UserRank yourRank = instance.Get<UserRankData>(null).yourRank;
			if (currentSeason == null || yourRank == null)
			{
				return false;
			}
			UserRankReward userRankReward = data.Get(yourRank.rank, yourRank.tier);
			return userRankReward != null && !userRankReward.isClaimed;
		}
	}
}
