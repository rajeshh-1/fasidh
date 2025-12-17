using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D49 RID: 3401
	public abstract class NotificationBadge : NotificationView
	{
		// Token: 0x060075B9 RID: 30137 RVA: 0x00105731 File Offset: 0x00103931
		public override void OnCheckedNotify()
		{
			base.OnCheckedNotify();
			this._badge.SafeActive(base.IsShow);
		}

		// Token: 0x0400318D RID: 12685
		[SerializeField]
		private GameObject _badge;
	}
}
