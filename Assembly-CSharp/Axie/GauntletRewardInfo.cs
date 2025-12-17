using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E21 RID: 3617
	public class GauntletRewardInfo : IItemPackRef
	{
		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x06007917 RID: 30999 RVA: 0x0010DDE7 File Offset: 0x0010BFE7
		[JsonIgnore]
		public string ItemPackId
		{
			get
			{
				return this.rewardPack;
			}
		}

		// Token: 0x04003423 RID: 13347
		public string id;

		// Token: 0x04003424 RID: 13348
		public string gauntletId;

		// Token: 0x04003425 RID: 13349
		public int battleWinAmount;

		// Token: 0x04003426 RID: 13350
		public int requiredWinStreak;

		// Token: 0x04003427 RID: 13351
		public int maxBattleLoseAmount;

		// Token: 0x04003428 RID: 13352
		public int minBattleLoseAmount;

		// Token: 0x04003429 RID: 13353
		public string rewardPack;

		// Token: 0x0400342A RID: 13354
		public string chestIcon;
	}
}
