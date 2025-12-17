using System;

namespace Axie
{
	// Token: 0x02000C60 RID: 3168
	public class RuneFilterBySeal : RuneFilterToggle
	{
		// Token: 0x06007039 RID: 28729 RVA: 0x000E4C78 File Offset: 0x000E2E78
		protected override bool MatchProperty(RuneInfo info)
		{
			return !info.Item().isNft;
		}
	}
}
