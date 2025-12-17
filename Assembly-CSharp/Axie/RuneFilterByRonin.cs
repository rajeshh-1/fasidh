using System;

namespace Axie
{
	// Token: 0x02000C5F RID: 3167
	public class RuneFilterByRonin : RuneFilterToggle
	{
		// Token: 0x06007037 RID: 28727 RVA: 0x000E4C6B File Offset: 0x000E2E6B
		protected override bool MatchProperty(RuneInfo info)
		{
			return info.Item().isNft;
		}
	}
}
