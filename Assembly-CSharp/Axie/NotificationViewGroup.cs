using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000D4E RID: 3406
	public abstract class NotificationViewGroup : NotificationBadge
	{
		// Token: 0x060075D0 RID: 30160 RVA: 0x001058D0 File Offset: 0x00103AD0
		protected override void Start()
		{
			base.Start();
			foreach (NotificationView notificationView in this._notifications)
			{
				notificationView.OnValueChanged.AddListener(new UnityAction<bool>(this.OnChildValueChanged));
			}
			base.CheckNotify();
		}

		// Token: 0x060075D1 RID: 30161 RVA: 0x00105940 File Offset: 0x00103B40
		public void AddChild(NotificationView child)
		{
			child.OnValueChanged.AddListener(new UnityAction<bool>(this.OnChildValueChanged));
			this._notifications.Add(child);
			base.CheckNotify();
		}

		// Token: 0x060075D2 RID: 30162 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnChildValueChanged(bool isShow)
		{
			base.CheckNotify();
		}

		// Token: 0x060075D3 RID: 30163 RVA: 0x0010596B File Offset: 0x00103B6B
		public override void DoCheckNotify()
		{
			this.CheckNotifyInChildren();
		}

		// Token: 0x060075D4 RID: 30164
		protected abstract void CheckNotifyInChildren();

		// Token: 0x04003195 RID: 12693
		[SerializeField]
		protected List<NotificationView> _notifications;
	}
}
