using System;

namespace Axie
{
	// Token: 0x02000E5A RID: 3674
	public class RuneDisenchantInfos : DataDict<RuneDisenchantInfo>
	{
		// Token: 0x06007965 RID: 31077 RVA: 0x0010E147 File Offset: 0x0010C347
		public RuneDisenchantInfo Get(RuneInfo runeInfo)
		{
			return base.Get(string.Format("{0}_{1}", runeInfo.Item().rarity, runeInfo.tier));
		}
	}
}
