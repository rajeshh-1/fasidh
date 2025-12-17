using System;

namespace Axie
{
	// Token: 0x02000B9B RID: 2971
	public class CharmFilterByRonin : CharmFilterToggle
	{
		// Token: 0x06006C75 RID: 27765 RVA: 0x000E4C6B File Offset: 0x000E2E6B
		protected override bool MatchProperty(CharmInfo info)
		{
			return info.Item().isNft;
		}
	}
}
