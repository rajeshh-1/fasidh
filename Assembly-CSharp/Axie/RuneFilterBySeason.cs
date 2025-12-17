using System;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x02000C56 RID: 3158
	public class RuneFilterBySeason : DataFilterRule<RuneInfo>
	{
		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x0600701C RID: 28700 RVA: 0x000E478A File Offset: 0x000E298A
		public override int Priority
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x0600701D RID: 28701 RVA: 0x000F2128 File Offset: 0x000F0328
		public override bool IsMatch(RuneInfo info)
		{
			SeasonInfo recentSeason = UnitySingleton<SeasonService>.instance.GetRecentSeason();
			if (this.seasonId == -2)
			{
				return info.IsNonSeason() || info.seasonId == recentSeason.id;
			}
			if (this.seasonId == -1)
			{
				return info.IsNonSeason();
			}
			return info.seasonId == this.seasonId;
		}

		// Token: 0x04002E55 RID: 11861
		public int seasonId;
	}
}
