using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001175 RID: 4469
	public class ExactTime_NotiTrigger : LocalNotificationTrigger
	{
		// Token: 0x06008628 RID: 34344 RVA: 0x00136C39 File Offset: 0x00134E39
		protected override bool CanTrigger(LocalNotificationInfo config)
		{
			return config.triggerType == NotificationTrigger.Exact;
		}

		// Token: 0x06008629 RID: 34345 RVA: 0x00136C44 File Offset: 0x00134E44
		protected override void Trigger(LocalNotificationInfo config)
		{
			string text = I2L.SafeGet(config.messageKey, null, null);
			if (!text.IsOk())
			{
				return;
			}
			DateTime scheduleTime = new DateTime(config.dateTime.Ticks, config.timeKind);
			if (config.timeKind == DateTimeKind.Utc)
			{
				scheduleTime = scheduleTime.ToLocalTime();
			}
			if (LocalPushNotification.Schedule(Application.productName, text, scheduleTime))
			{
				Debug.Log("[Local Notification] Schedule noti: " + scheduleTime.ToString() + " - " + text);
			}
		}
	}
}
