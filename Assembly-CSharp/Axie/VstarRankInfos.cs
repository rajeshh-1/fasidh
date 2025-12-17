using System;

namespace Axie
{
	// Token: 0x02000E84 RID: 3716
	public class VstarRankInfos : DataDict<VstarRankInfo>
	{
		// Token: 0x060079B6 RID: 31158 RVA: 0x0010E51E File Offset: 0x0010C71E
		public VstarRankInfo Get(SeasonRank rank, int tier)
		{
			return base.Get(string.Format("{0}{1}", rank, tier));
		}
	}
}
