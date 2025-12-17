using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001177 RID: 4471
	public class FromTime_NotiTrigger : LocalNotificationTrigger
	{
		// Token: 0x0600862E RID: 34350 RVA: 0x00136D43 File Offset: 0x00134F43
		protected override bool CanTrigger(LocalNotificationInfo config)
		{
			return config.triggerType == NotificationTrigger.From;
		}

		// Token: 0x0600862F RID: 34351 RVA: 0x00136D50 File Offset: 0x00134F50
		protected override void Trigger(LocalNotificationInfo config)
		{
			string text = I2L.SafeGet(config.messageKey, null, null);
			if (!text.IsOk())
			{
				return;
			}
			DateTime scheduleTime = DateTime.Now.AddTicks(config.ConvertedTimeSpan.Ticks);
			if (LocalPushNotification.Schedule(Application.productName, text, scheduleTime))
			{
				Debug.Log("[Local Notification] Schedule noti: " + scheduleTime.ToString() + " - " + text);
			}
		}
	}
}
