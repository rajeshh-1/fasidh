using System;

namespace Axie
{
	// Token: 0x02000F24 RID: 3876
	public interface IRankTier
	{
		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x06007C93 RID: 31891
		// (set) Token: 0x06007C94 RID: 31892
		SeasonRank rank { get; set; }

		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x06007C95 RID: 31893
		// (set) Token: 0x06007C96 RID: 31894
		int tier { get; set; }
	}
}
