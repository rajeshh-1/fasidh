using System;

namespace Axie
{
	// Token: 0x02000F25 RID: 3877
	public class RankTier : IRankTier
	{
		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x06007C97 RID: 31895 RVA: 0x00115F81 File Offset: 0x00114181
		// (set) Token: 0x06007C98 RID: 31896 RVA: 0x00115F89 File Offset: 0x00114189
		public SeasonRank rank { get; set; }

		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x06007C99 RID: 31897 RVA: 0x00115F92 File Offset: 0x00114192
		// (set) Token: 0x06007C9A RID: 31898 RVA: 0x00115F9A File Offset: 0x0011419A
		public int tier { get; set; }
	}
}
