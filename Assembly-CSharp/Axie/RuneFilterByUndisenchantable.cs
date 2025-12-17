using System;

namespace Axie
{
	// Token: 0x02000C5E RID: 3166
	public class RuneFilterByUndisenchantable : RuneFilterToggle
	{
		// Token: 0x06007035 RID: 28725 RVA: 0x000D357A File Offset: 0x000D177A
		protected override bool MatchProperty(RuneInfo info)
		{
			return !info.disenchantable;
		}
	}
}
