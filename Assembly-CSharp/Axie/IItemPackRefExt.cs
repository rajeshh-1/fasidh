using System;
using Core;

namespace Axie
{
	// Token: 0x02000E92 RID: 3730
	public static class IItemPackRefExt
	{
		// Token: 0x060079E2 RID: 31202 RVA: 0x0010EC76 File Offset: 0x0010CE76
		public static ItemPackInfo ItemPack(this IItemPackRef info)
		{
			return Locator<DataSystem>.Instance.Get<ItemPackInfos>(null).Get(info.ItemPackId);
		}
	}
}
