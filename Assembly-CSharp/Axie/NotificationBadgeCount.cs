using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D4A RID: 3402
	public abstract class NotificationBadgeCount : NotificationView
	{
		// Token: 0x060075BB RID: 30139 RVA: 0x00105754 File Offset: 0x00103954
		public override void OnCheckedNotify()
		{
			base.OnCheckedNotify();
			int num = Mathf.Min(base.Count, this._showLimitCount);
			this._txtNumber.SafeText(num);
			this._badge.SafeActive(base.IsShow);
		}

		// Token: 0x0400318E RID: 12686
		[SerializeField]
		private GameObject _badge;

		// Token: 0x0400318F RID: 12687
		[SerializeField]
		private TMP_Text _txtNumber;

		// Token: 0x04003190 RID: 12688
		[SerializeField]
		private int _showLimitCount = 99;
	}
}
