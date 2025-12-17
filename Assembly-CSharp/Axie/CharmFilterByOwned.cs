using System;

namespace Axie
{
	// Token: 0x02000B9D RID: 2973
	public class CharmFilterByOwned : CharmFilterToggle
	{
		// Token: 0x06006C79 RID: 27769 RVA: 0x000E4C88 File Offset: 0x000E2E88
		protected override bool MatchProperty(CharmInfo info)
		{
			return GameServerAPI.UserItems.HasItem(info.Id);
		}
	}
}
