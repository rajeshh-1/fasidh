using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02000CA2 RID: 3234
	public class ExpireItemBadge : NotificationBadge
	{
		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x060071AB RID: 29099 RVA: 0x000F8628 File Offset: 0x000F6828
		private string[] categories
		{
			get
			{
				List<string> list = new List<string>
				{
					""
				};
				foreach (object obj in Enum.GetValues(typeof(ItemCategory)))
				{
					list.Add(obj.ToString());
				}
				return list.ToArray();
			}
		}

		// Token: 0x060071AC RID: 29100 RVA: 0x000F86A4 File Offset: 0x000F68A4
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
			base.CheckNotify();
		}

		// Token: 0x060071AD RID: 29101 RVA: 0x000F86C3 File Offset: 0x000F68C3
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
		}

		// Token: 0x060071AE RID: 29102 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnUserItemsChanged(UserItemsData arg1, UserItemsData arg2)
		{
			base.CheckNotify();
		}

		// Token: 0x060071AF RID: 29103 RVA: 0x000F86DC File Offset: 0x000F68DC
		public void SetCategory(string cat)
		{
			this.category = cat;
		}

		// Token: 0x060071B0 RID: 29104 RVA: 0x000F86E8 File Offset: 0x000F68E8
		public override void DoCheckNotify()
		{
			ItemInfos items = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
			base.Count = GameServerAPI.UserItems.Items.Count(delegate(UserItem e)
			{
				ItemInfo itemInfo;
				return e.quantity >= 1 && items.TryGet(e.itemID, out itemInfo) && (!this.category.IsOk() || !(itemInfo.category.ToString() != this.category)) && itemInfo.CanExpire() && itemInfo.WillExpireSoon();
			});
		}

		// Token: 0x04002F58 RID: 12120
		public string category;
	}
}
