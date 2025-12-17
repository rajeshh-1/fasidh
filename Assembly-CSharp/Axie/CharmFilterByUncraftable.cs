using System;

namespace Axie
{
	// Token: 0x02000B98 RID: 2968
	public class CharmFilterByUncraftable : CharmFilterToggle
	{
		// Token: 0x06006C6F RID: 27759 RVA: 0x000E4C58 File Offset: 0x000E2E58
		protected override bool MatchProperty(CharmInfo info)
		{
			return !info.craftable;
		}
	}
}
