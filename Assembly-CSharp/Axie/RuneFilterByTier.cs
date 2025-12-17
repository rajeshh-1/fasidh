using System;

namespace Axie
{
	// Token: 0x02000C5A RID: 3162
	public class RuneFilterByTier : DataFilterRule<RuneInfo>
	{
		// Token: 0x0600702D RID: 28717 RVA: 0x000F2474 File Offset: 0x000F0674
		public override bool IsMatch(RuneInfo info)
		{
			return info.tier == this.tier;
		}

		// Token: 0x04002E5B RID: 11867
		public int tier;
	}
}
