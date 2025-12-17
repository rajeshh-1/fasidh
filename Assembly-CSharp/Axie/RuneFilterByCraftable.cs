using System;

namespace Axie
{
	// Token: 0x02000C5B RID: 3163
	public class RuneFilterByCraftable : RuneFilterToggle
	{
		// Token: 0x0600702F RID: 28719 RVA: 0x000F2484 File Offset: 0x000F0684
		protected override bool MatchProperty(RuneInfo info)
		{
			return info.craftable;
		}
	}
}
