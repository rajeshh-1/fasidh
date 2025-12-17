using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000D35 RID: 3381
	public class CategoryNewItemBadge : NotificationBadge
	{
		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x0600755F RID: 30047 RVA: 0x00104E20 File Offset: 0x00103020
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

		// Token: 0x06007560 RID: 30048 RVA: 0x00104E9C File Offset: 0x0010309C
		protected override void OnEnable()
		{
			base.OnEnable();
			UnitySingleton<UserItemService>.instance.OnNewItemStatusChanged.AddListener(new UnityAction(this.CheckNotify));
			base.CheckNotify();
		}

		// Token: 0x06007561 RID: 30049 RVA: 0x00104EC6 File Offset: 0x001030C6
		protected override void OnDisable()
		{
			base.OnDisable();
			if (UnitySingleton<UserItemService>.instance != null)
			{
				UnitySingleton<UserItemService>.instance.OnNewItemStatusChanged.RemoveListener(new UnityAction(this.CheckNotify));
			}
		}

		// Token: 0x06007562 RID: 30050 RVA: 0x00104EF7 File Offset: 0x001030F7
		public void SetCategory(string category)
		{
			this._category = category;
		}

		// Token: 0x06007563 RID: 30051 RVA: 0x00104F00 File Offset: 0x00103100
		public override void DoCheckNotify()
		{
			base.Count = UnitySingleton<UserItemService>.instance.HaveNewItem(this._category);
		}

		// Token: 0x0400317D RID: 12669
		[SerializeField]
		private string _category;
	}
}
