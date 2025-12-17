using System;
using AxieCore.Singleton;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000D48 RID: 3400
	public class NewsNotification : NotificationBadgeCount
	{
		// Token: 0x060075B4 RID: 30132 RVA: 0x001056D3 File Offset: 0x001038D3
		protected override void OnEnable()
		{
			base.OnEnable();
			UnitySingleton<NewsService>.instance.ChangedEvent.AddListener(new UnityAction(this.OnNewsChanged));
			base.CheckNotify();
		}

		// Token: 0x060075B5 RID: 30133 RVA: 0x001056FC File Offset: 0x001038FC
		protected override void OnDisable()
		{
			base.OnDisable();
			UnitySingleton<NewsService>.instance.ChangedEvent.RemoveListener(new UnityAction(this.OnNewsChanged));
		}

		// Token: 0x060075B6 RID: 30134 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnNewsChanged()
		{
			base.CheckNotify();
		}

		// Token: 0x060075B7 RID: 30135 RVA: 0x0010571F File Offset: 0x0010391F
		public override void DoCheckNotify()
		{
			base.Count = UnitySingleton<NewsService>.instance.GetUnreadCount();
		}
	}
}
