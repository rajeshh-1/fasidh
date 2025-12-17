using System;

namespace Axie
{
	// Token: 0x02001075 RID: 4213
	public class UserItemsData : UserResponseData<UserItem>
	{
		// Token: 0x060081FE RID: 33278 RVA: 0x00128CE0 File Offset: 0x00126EE0
		public UserItem SafeFind(string id)
		{
			UserItem userItem = this.Find(id);
			if (userItem == null)
			{
				userItem = new UserItem
				{
					itemID = id
				};
			}
			return userItem;
		}

		// Token: 0x060081FF RID: 33279 RVA: 0x00128D06 File Offset: 0x00126F06
		public int GetQuantity(string id)
		{
			return this.SafeFind(id).quantity;
		}

		// Token: 0x06008200 RID: 33280 RVA: 0x00128D14 File Offset: 0x00126F14
		public bool HasItem(string id)
		{
			return this.GetQuantity(id) > 0;
		}
	}
}
