using System;

namespace Axie
{
	// Token: 0x02000C61 RID: 3169
	public class RuneFilterByOwned : RuneFilterToggle
	{
		// Token: 0x0600703B RID: 28731 RVA: 0x000F24A7 File Offset: 0x000F06A7
		protected override bool MatchProperty(RuneInfo info)
		{
			return GameServerAPI.UserItems.HasItem(info.Id);
		}
	}
}
