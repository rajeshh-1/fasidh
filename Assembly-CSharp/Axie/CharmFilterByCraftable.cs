using System;

namespace Axie
{
	// Token: 0x02000B97 RID: 2967
	public class CharmFilterByCraftable : CharmFilterToggle
	{
		// Token: 0x06006C6D RID: 27757 RVA: 0x000E4C48 File Offset: 0x000E2E48
		protected override bool MatchProperty(CharmInfo info)
		{
			return info.craftable;
		}
	}
}
