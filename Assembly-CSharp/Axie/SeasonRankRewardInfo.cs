using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E61 RID: 3681
	public class SeasonRankRewardInfo : ISeasonRef, IItemPackRef, IRankRef
	{
		// Token: 0x1700155A RID: 5466
		// (get) Token: 0x06007975 RID: 31093 RVA: 0x0010E293 File Offset: 0x0010C493
		[JsonIgnore]
		public int SeasonId
		{
			get
			{
				return this.seasonId;
			}
		}

		// Token: 0x1700155B RID: 5467
		// (get) Token: 0x06007976 RID: 31094 RVA: 0x0010E29B File Offset: 0x0010C49B
		[JsonIgnore]
		public string ItemPackId
		{
			get
			{
				return this.reward;
			}
		}

		// Token: 0x1700155C RID: 5468
		// (get) Token: 0x06007977 RID: 31095 RVA: 0x0010E2A3 File Offset: 0x0010C4A3
		[JsonIgnore]
		public SeasonRank Rank
		{
			get
			{
				return this.rank;
			}
		}

		// Token: 0x1700155D RID: 5469
		// (get) Token: 0x06007978 RID: 31096 RVA: 0x0010E2AB File Offset: 0x0010C4AB
		[JsonIgnore]
		public int Tier
		{
			get
			{
				return this.tier;
			}
		}

		// Token: 0x04003505 RID: 13573
		public int seasonId;

		// Token: 0x04003506 RID: 13574
		public SeasonRank rank;

		// Token: 0x04003507 RID: 13575
		public int tier;

		// Token: 0x04003508 RID: 13576
		[CSVHeader("free_reward")]
		public string reward;
	}
}
