using System;

namespace Axie
{
	// Token: 0x02000D4B RID: 3403
	public class NotificationGroupAll : NotificationViewGroup
	{
		// Token: 0x060075BD RID: 30141 RVA: 0x001057AC File Offset: 0x001039AC
		protected override void CheckNotifyInChildren()
		{
			int count = 1;
			for (int i = 0; i < this._notifications.Count; i++)
			{
				if (this._notifications[i].Count <= 0)
				{
					count = 0;
					break;
				}
			}
			base.Count = count;
		}
	}
}
