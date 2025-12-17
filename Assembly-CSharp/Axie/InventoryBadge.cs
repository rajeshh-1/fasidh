using System;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x02000D3F RID: 3391
	public class InventoryBadge : NotificationGroupAny
	{
		// Token: 0x0600758E RID: 30094 RVA: 0x001052C6 File Offset: 0x001034C6
		protected override void OnEnable()
		{
			base.OnEnable();
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Combine(instance.OnItemChange, new Action(this.CheckNotify));
			base.CheckNotify();
		}

		// Token: 0x0600758F RID: 30095 RVA: 0x001052FB File Offset: 0x001034FB
		protected override void OnDisable()
		{
			base.OnDisable();
			if (UnitySingleton<UserItemService>.UnsafeInstance != null)
			{
				UserItemService unsafeInstance = UnitySingleton<UserItemService>.UnsafeInstance;
				unsafeInstance.OnItemChange = (Action)Delegate.Remove(unsafeInstance.OnItemChange, new Action(this.CheckNotify));
			}
		}

		// Token: 0x06007590 RID: 30096 RVA: 0x00105338 File Offset: 0x00103538
		protected override void CheckNotifyInChildren()
		{
			UserItem userItem = GameServerAPI.UserItems.Find("feature_inventory");
			if (userItem == null || userItem.quantity <= 0)
			{
				base.Count = 0;
				return;
			}
			base.CheckNotifyInChildren();
		}
	}
}
