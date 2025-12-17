using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02001085 RID: 4229
	public class InventorySystem
	{
		// Token: 0x06008237 RID: 33335 RVA: 0x00129928 File Offset: 0x00127B28
		public void SetItems(IEnumerable<ItemQuantity> itemQuantities)
		{
			if (itemQuantities == null)
			{
				return;
			}
			foreach (ItemQuantity item in itemQuantities)
			{
				this.SetItem(item);
			}
		}

		// Token: 0x06008238 RID: 33336 RVA: 0x00129974 File Offset: 0x00127B74
		public List<ItemQuantity> SetAndGetChanges(IEnumerable<ItemQuantity> itemQuantities)
		{
			List<ItemQuantity> list = new List<ItemQuantity>();
			if (itemQuantities == null)
			{
				return list;
			}
			foreach (ItemQuantity itemQuantity in itemQuantities)
			{
				ItemQuantity item = new ItemQuantity
				{
					itemId = itemQuantity.itemId,
					quantity = itemQuantity.quantity - this.GetQuantity(itemQuantity.itemId)
				};
				list.Add(item);
				this.SetItem(itemQuantity);
			}
			return list;
		}

		// Token: 0x06008239 RID: 33337 RVA: 0x001299FC File Offset: 0x00127BFC
		public void AddItems(IEnumerable<ItemQuantity> itemQuantities)
		{
			if (itemQuantities == null)
			{
				return;
			}
			foreach (ItemQuantity itemQuantity in itemQuantities)
			{
				this.AddItem(itemQuantity);
			}
		}

		// Token: 0x0600823A RID: 33338 RVA: 0x00129A48 File Offset: 0x00127C48
		public void SetItem(ItemQuantity itemQuantity)
		{
			UserItemsData userItems = GameServerAPI.UserItems;
			UserItem userItem = userItems.Find(itemQuantity.itemId);
			if (userItem == null)
			{
				userItems.Add(new UserItem
				{
					itemID = itemQuantity.itemId,
					quantity = itemQuantity.quantity
				});
				return;
			}
			userItem.quantity = itemQuantity.quantity;
		}

		// Token: 0x0600823B RID: 33339 RVA: 0x00129A9C File Offset: 0x00127C9C
		public void AddItem(ItemQuantity itemQuantity)
		{
			UserItemsData userItems = GameServerAPI.UserItems;
			UserItem userItem = userItems.Find(itemQuantity.itemId);
			if (userItem != null)
			{
				userItem.quantity += itemQuantity.quantity;
				return;
			}
			userItems.Add(new UserItem
			{
				itemID = itemQuantity.itemId,
				quantity = itemQuantity.quantity
			});
		}

		// Token: 0x0600823C RID: 33340 RVA: 0x00129AF7 File Offset: 0x00127CF7
		public int GetQuantity(string itemId)
		{
			UserItem userItem = GameServerAPI.UserItems.Find(itemId);
			if (userItem == null)
			{
				return 0;
			}
			return userItem.quantity;
		}
	}
}
