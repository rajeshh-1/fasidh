using System;
using Core;

namespace Axie
{
	// Token: 0x02000E93 RID: 3731
	public static class IItemRefExt
	{
		// Token: 0x060079E3 RID: 31203 RVA: 0x0010EC8E File Offset: 0x0010CE8E
		public static ItemInfo Item(this IItemRef item)
		{
			return Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(item.ItemId);
		}
	}
}
