using System;

namespace Axie
{
	// Token: 0x02000B96 RID: 2966
	public class CharmFilterByTier : DataFilterRule<CharmInfo>
	{
		// Token: 0x06006C6B RID: 27755 RVA: 0x000E4C38 File Offset: 0x000E2E38
		public override bool IsMatch(CharmInfo info)
		{
			return info.tier == this.tier;
		}

		// Token: 0x04002BB5 RID: 11189
		public int tier;
	}
}
