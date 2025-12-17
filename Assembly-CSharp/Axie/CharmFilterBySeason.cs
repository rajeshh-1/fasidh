using System;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x02000B90 RID: 2960
	public class CharmFilterBySeason : DataFilterRule<CharmInfo>
	{
		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x06006C51 RID: 27729 RVA: 0x000E478A File Offset: 0x000E298A
		public override int Priority
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x06006C52 RID: 27730 RVA: 0x000E4790 File Offset: 0x000E2990
		public override bool IsMatch(CharmInfo info)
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

		// Token: 0x04002BAC RID: 11180
		public int seasonId;
	}
}
