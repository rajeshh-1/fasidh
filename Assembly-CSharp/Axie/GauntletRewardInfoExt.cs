using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000E91 RID: 3729
	public static class GauntletRewardInfoExt
	{
		// Token: 0x060079E1 RID: 31201 RVA: 0x0010EC69 File Offset: 0x0010CE69
		public static List<ItemPackEntry> GetRewardItems(this GauntletRewardInfo info)
		{
			return info.ItemPack().entries;
		}
	}
}
