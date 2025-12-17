using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D47 RID: 3399
	public class NewItemBadge : NotificationBadge
	{
		// Token: 0x060075B0 RID: 30128 RVA: 0x001052C6 File Offset: 0x001034C6
		protected override void OnEnable()
		{
			base.OnEnable();
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Combine(instance.OnItemChange, new Action(this.CheckNotify));
			base.CheckNotify();
		}

		// Token: 0x060075B1 RID: 30129 RVA: 0x0010562D File Offset: 0x0010382D
		protected override void OnDisable()
		{
			base.OnDisable();
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Remove(instance.OnItemChange, new Action(this.CheckNotify));
		}

		// Token: 0x060075B2 RID: 30130 RVA: 0x0010565C File Offset: 0x0010385C
		public override void DoCheckNotify()
		{
			int num = 0;
			foreach (ItemType type in this._types)
			{
				num += UnitySingleton<UserItemService>.instance.HaveNewItem(type);
			}
			base.Count = num;
		}

		// Token: 0x0400318C RID: 12684
		[SerializeField]
		private List<ItemType> _types = new List<ItemType>();
	}
}
