using System;

namespace Axie
{
	// Token: 0x02000D4C RID: 3404
	public class NotificationGroupAny : NotificationViewGroup
	{
		// Token: 0x060075BF RID: 30143 RVA: 0x001057F8 File Offset: 0x001039F8
		protected override void CheckNotifyInChildren()
		{
			int count = 0;
			for (int i = 0; i < this._notifications.Count; i++)
			{
				if (this._notifications[i].Count > 0)
				{
					count = 1;
					break;
				}
			}
			base.Count = count;
		}
	}
}
