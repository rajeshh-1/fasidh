using System;

namespace Axie
{
	// Token: 0x02000B9C RID: 2972
	public class CharmFilterBySeal : CharmFilterToggle
	{
		// Token: 0x06006C77 RID: 27767 RVA: 0x000E4C78 File Offset: 0x000E2E78
		protected override bool MatchProperty(CharmInfo info)
		{
			return !info.Item().isNft;
		}
	}
}
