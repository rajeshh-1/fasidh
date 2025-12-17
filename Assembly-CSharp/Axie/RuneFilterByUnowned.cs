using System;

namespace Axie
{
	// Token: 0x02000C62 RID: 3170
	public class RuneFilterByUnowned : RuneFilterToggle
	{
		// Token: 0x0600703D RID: 28733 RVA: 0x000F24B9 File Offset: 0x000F06B9
		protected override bool MatchProperty(RuneInfo info)
		{
			return !GameServerAPI.UserItems.HasItem(info.Id);
		}
	}
}
