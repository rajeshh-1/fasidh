using System;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x02000C43 RID: 3139
	public class RuneCharmBadge : NotificationBadge
	{
		// Token: 0x06006F9F RID: 28575 RVA: 0x000F0614 File Offset: 0x000EE814
		protected override void OnEnable()
		{
			base.OnEnable();
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Combine(instance.OnItemChange, new Action(this.CheckNotify));
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
			base.CheckNotify();
		}

		// Token: 0x06006FA0 RID: 28576 RVA: 0x000F0665 File Offset: 0x000EE865
		protected override void OnDisable()
		{
			base.OnDisable();
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Remove(instance.OnItemChange, new Action(this.CheckNotify));
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
		}

		// Token: 0x06006FA1 RID: 28577 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnUserItemsChanged(UserItemsData oldData, UserItemsData newData)
		{
			base.CheckNotify();
		}

		// Token: 0x06006FA2 RID: 28578 RVA: 0x000F06B0 File Offset: 0x000EE8B0
		public override void DoCheckNotify()
		{
			int num = UnitySingleton<UserItemService>.instance.HaveNewItem(ItemType.Rune);
			int num2 = UnitySingleton<UserItemService>.instance.HaveNewItem(ItemType.Charm);
			int num3 = UnitySingleton<UserItemService>.instance.HaveNewItem(ItemType.Sticker);
			base.Count = num + num2 + num3;
		}
	}
}
