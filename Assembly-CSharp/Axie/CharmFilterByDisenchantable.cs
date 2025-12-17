using System;

namespace Axie
{
	// Token: 0x02000B99 RID: 2969
	public class CharmFilterByDisenchantable : CharmFilterToggle
	{
		// Token: 0x06006C71 RID: 27761 RVA: 0x000E4C63 File Offset: 0x000E2E63
		protected override bool MatchProperty(CharmInfo info)
		{
			return info.disenchantable;
		}
	}
}
