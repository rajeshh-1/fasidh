using System;
using Axie;
using EasyButtons;

namespace Home.HomePvE
{
	// Token: 0x0200018F RID: 399
	public class UserItemView : ItemView
	{
		// Token: 0x06000A5C RID: 2652 RVA: 0x0001DB2F File Offset: 0x0001BD2F
		private void Start()
		{
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
			this.Reload();
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x0001DB48 File Offset: 0x0001BD48
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x0001DB64 File Offset: 0x0001BD64
		private void OnUserItemsChanged(UserItemsData olddata, UserItemsData newData)
		{
			UserItem other = olddata.Find(this.itemId);
			UserItem userItem = newData.Find(this.itemId);
			if (userItem == null)
			{
				return;
			}
			if (!userItem.Equals(other))
			{
				this.Reload();
			}
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0001DBA0 File Offset: 0x0001BDA0
		[Button]
		public void Reload()
		{
			this.userItem = GameServerAPI.UserItems.Find(this.itemId);
			if (this.userItem == null)
			{
				this.userItem = new UserItem
				{
					itemID = this.itemId,
					quantity = 0
				};
			}
			this.Setup(this.userItem);
			base.gameObject.SafeActive(true);
		}

		// Token: 0x04000651 RID: 1617
		public string itemId;
	}
}
