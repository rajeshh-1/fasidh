using System;

namespace Axie
{
	// Token: 0x02000C5D RID: 3165
	public class RuneFilterByDisenchantable : RuneFilterToggle
	{
		// Token: 0x06007033 RID: 28723 RVA: 0x000F249F File Offset: 0x000F069F
		protected override bool MatchProperty(RuneInfo info)
		{
			return info.disenchantable;
		}
	}
}
