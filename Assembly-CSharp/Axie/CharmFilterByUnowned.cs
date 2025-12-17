using System;

namespace Axie
{
	// Token: 0x02000B9E RID: 2974
	public class CharmFilterByUnowned : CharmFilterToggle
	{
		// Token: 0x06006C7B RID: 27771 RVA: 0x000E4C9A File Offset: 0x000E2E9A
		protected override bool MatchProperty(CharmInfo info)
		{
			return !GameServerAPI.UserItems.HasItem(info.Id);
		}
	}
}
