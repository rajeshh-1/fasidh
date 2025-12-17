using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x020010E7 RID: 4327
	public static class ItemQuantityExt
	{
		// Token: 0x060083F7 RID: 33783 RVA: 0x00130CF4 File Offset: 0x0012EEF4
		public static List<UserItem> ToUserItems(this List<ItemQuantity> itemQuantities)
		{
			List<UserItem> list = new List<UserItem>();
			foreach (ItemQuantity itemQuantity in itemQuantities)
			{
				list.Add(new UserItem
				{
					itemID = itemQuantity.itemId,
					quantity = itemQuantity.quantity
				});
			}
			return list;
		}

		// Token: 0x060083F8 RID: 33784 RVA: 0x00130D68 File Offset: 0x0012EF68
		public static List<ItemQuantity> Clone(this List<ItemQuantity> itemQuantities)
		{
			List<ItemQuantity> list = new List<ItemQuantity>();
			foreach (ItemQuantity itemQuantity in itemQuantities)
			{
				list.Add(itemQuantity.Clone());
			}
			return list;
		}
	}
}
