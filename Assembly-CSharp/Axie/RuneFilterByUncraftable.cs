using System;

namespace Axie
{
	// Token: 0x02000C5C RID: 3164
	public class RuneFilterByUncraftable : RuneFilterToggle
	{
		// Token: 0x06007031 RID: 28721 RVA: 0x000F2494 File Offset: 0x000F0694
		protected override bool MatchProperty(RuneInfo info)
		{
			return !info.craftable;
		}
	}
}
