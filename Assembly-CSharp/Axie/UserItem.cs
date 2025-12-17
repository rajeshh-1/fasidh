using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010D4 RID: 4308
	public class UserItem : IUserData, IEquatable<UserItem>, IItemRef
	{
		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x060083B9 RID: 33721 RVA: 0x0013017A File Offset: 0x0012E37A
		public string Id
		{
			get
			{
				return this.itemID;
			}
		}

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x060083BA RID: 33722 RVA: 0x0013017A File Offset: 0x0012E37A
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemID;
			}
		}

		// Token: 0x060083BB RID: 33723 RVA: 0x00130184 File Offset: 0x0012E384
		public override bool Equals(object obj)
		{
			UserItem userItem = obj as UserItem;
			return userItem != null && this.Equals(userItem);
		}

		// Token: 0x060083BC RID: 33724 RVA: 0x001301A4 File Offset: 0x0012E3A4
		public bool Equals(UserItem other)
		{
			return other != null && this.itemID == other.itemID && this.quantity == other.quantity;
		}

		// Token: 0x060083BD RID: 33725 RVA: 0x001301CE File Offset: 0x0012E3CE
		public override int GetHashCode()
		{
			return ((this.itemID != null) ? this.itemID.GetHashCode() : 0) * 397 ^ this.quantity;
		}

		// Token: 0x04003D43 RID: 15683
		public string itemID;

		// Token: 0x04003D44 RID: 15684
		public int quantity;
	}
}
