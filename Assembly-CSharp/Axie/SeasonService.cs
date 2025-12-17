using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D91 RID: 3473
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class SeasonService : UnitySingleton<SeasonService>
	{
		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x06007774 RID: 30580 RVA: 0x0010A9D4 File Offset: 0x00108BD4
		private SeasonInfos seasons
		{
			get
			{
				return Locator<DataSystem>.Instance.Get<SeasonInfos>(null);
			}
		}

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x06007775 RID: 30581 RVA: 0x000A825B File Offset: 0x000A645B
		private DataSystem DataSystem
		{
			get
			{
				return Locator<DataSystem>.Instance;
			}
		}

		// Token: 0x06007776 RID: 30582 RVA: 0x0010A9E4 File Offset: 0x00108BE4
		public List<int> GetDisplaySeasonIds()
		{
			SeasonInfo theCurrentSeason = this.GetCurrentSeason() ?? this.GetPreviousSeason();
			if (theCurrentSeason != null)
			{
				return (from x in this.seasons
				select x.id into seasonId
				where seasonId <= theCurrentSeason.id
				select seasonId).ToList<int>();
			}
			return (from x in this.seasons
			select x.id).ToList<int>();
		}

		// Token: 0x06007777 RID: 30583 RVA: 0x0010AA88 File Offset: 0x00108C88
		public List<SeasonInfo> GetDisplaySeasons()
		{
			SeasonInfo theCurrentSeason = this.GetCurrentSeason() ?? this.GetPreviousSeason();
			if (theCurrentSeason != null)
			{
				return (from season in this.seasons
				where season.id <= theCurrentSeason.id
				select season).ToList<SeasonInfo>();
			}
			return this.seasons.ToList<SeasonInfo>();
		}

		// Token: 0x06007778 RID: 30584 RVA: 0x0010AAE1 File Offset: 0x00108CE1
		public SeasonInfo GetCurrentSeason()
		{
			return this.seasons.FirstOrDefault(new Func<SeasonInfo, bool>(SeasonService.<GetCurrentSeason>g__isValid|12_0));
		}

		// Token: 0x06007779 RID: 30585 RVA: 0x0010AAFC File Offset: 0x00108CFC
		public SeasonInfo GetPreviousSeason()
		{
			SeasonService.<>c__DisplayClass13_0 CS$<>8__locals1 = new SeasonService.<>c__DisplayClass13_0();
			SeasonService.<>c__DisplayClass13_0 CS$<>8__locals2 = CS$<>8__locals1;
			SeasonInfo currentSeason = this.GetCurrentSeason();
			CS$<>8__locals2.targetTime = ((currentSeason != null) ? currentSeason.startDate : DateTime.UtcNow);
			SeasonInfo seasonInfo = this.seasons.LastOrDefault((SeasonInfo r) => r.endDate < CS$<>8__locals1.targetTime);
			if (seasonInfo == null)
			{
				Debug.LogError("Don't have previous season");
			}
			return seasonInfo;
		}

		// Token: 0x0600777A RID: 30586 RVA: 0x0010AB4F File Offset: 0x00108D4F
		public SeasonInfo GetRecentSeason()
		{
			if (this.cacheRecentSeasonFrame != Time.frameCount)
			{
				this.cacheRecentSeason = (this.GetCurrentSeason() ?? this.GetPreviousSeason());
				this.cacheRecentSeasonFrame = Time.frameCount;
			}
			return this.cacheRecentSeason;
		}

		// Token: 0x0600777B RID: 30587 RVA: 0x0010AB85 File Offset: 0x00108D85
		public bool IsOffSeason()
		{
			return this.GetCurrentSeason() == null && this.GetPreviousSeason() != null;
		}

		// Token: 0x0600777C RID: 30588 RVA: 0x0010AB9C File Offset: 0x00108D9C
		public SeasonInfo GetPreviousSeason(SeasonInfo target)
		{
			DateTime targetTime = (target != null) ? target.startDate : DateTime.UtcNow;
			SeasonInfo seasonInfo = this.seasons.LastOrDefault((SeasonInfo season) => season.endDate < targetTime);
			if (seasonInfo == null)
			{
				Debug.LogError("Don't have previous season");
			}
			return seasonInfo;
		}

		// Token: 0x0600777D RID: 30589 RVA: 0x0010ABEC File Offset: 0x00108DEC
		public List<SeasonRankRewardInfo> GetListSeasonRankReward(SeasonInfo season)
		{
			if (season == null)
			{
				return null;
			}
			return (from x in Locator<DataSystem>.Instance.Get<SeasonRankRewardInfos>(null)
			where x.seasonId == season.id
			select x).ToList<SeasonRankRewardInfo>();
		}

		// Token: 0x0600777E RID: 30590 RVA: 0x0010AC34 File Offset: 0x00108E34
		public int GetCurrentEra()
		{
			SeasonInfo currentSeason = this.GetCurrentSeason();
			if (currentSeason == null)
			{
				return -1;
			}
			IEnumerable<SeasonEndRewardInfo> enumerable = from x in this.DataSystem.Get<SeasonEndRewardInfos>(null)
			where x.seasonId == currentSeason.id
			select x;
			if (enumerable.Count<SeasonEndRewardInfo>() == 0)
			{
				Debug.LogError(string.Format("[SeasonService] Could not found reward for this season [{0}]", currentSeason.id));
				return -1;
			}
			foreach (SeasonEndRewardInfo seasonEndRewardInfo in enumerable)
			{
				if (DateTime.Compare(DateTime.UtcNow, seasonEndRewardInfo.endDate) < 0)
				{
					return seasonEndRewardInfo.milestone;
				}
			}
			return enumerable.Last<SeasonEndRewardInfo>().milestone;
		}

		// Token: 0x06007780 RID: 30592 RVA: 0x0010AD0C File Offset: 0x00108F0C
		[CompilerGenerated]
		internal static bool <GetCurrentSeason>g__isValid|12_0(SeasonInfo season)
		{
			return season.startDate <= DateTime.UtcNow && season.endDate >= DateTime.UtcNow;
		}

		// Token: 0x04003255 RID: 12885
		private SeasonInfo cacheRecentSeason;

		// Token: 0x04003256 RID: 12886
		private int cacheRecentSeasonFrame;

		// Token: 0x04003257 RID: 12887
		public const int kAllSeasonId = -2;

		// Token: 0x04003258 RID: 12888
		public const int kNonSeasonalId = -1;

		// Token: 0x04003259 RID: 12889
		public const int kUnknownSeasonId = -999;

		// Token: 0x02000D92 RID: 3474
		public enum EraIds
		{
			// Token: 0x0400325B RID: 12891
			Rare = 1,
			// Token: 0x0400325C RID: 12892
			Epic,
			// Token: 0x0400325D RID: 12893
			Mystic,
			// Token: 0x0400325E RID: 12894
			Final,
			// Token: 0x0400325F RID: 12895
			OffSeason
		}
	}
}
