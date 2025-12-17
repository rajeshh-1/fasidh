using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001176 RID: 4470
	public class ForagingBoxFull_NotiTrigger : LocalNotificationTrigger
	{
		// Token: 0x0600862B RID: 34347 RVA: 0x00136CC3 File Offset: 0x00134EC3
		protected override bool CanTrigger(LocalNotificationInfo config)
		{
			return config.triggerType == NotificationTrigger.ForagingBoxFull;
		}

		// Token: 0x0600862C RID: 34348 RVA: 0x00136CD0 File Offset: 0x00134ED0
		protected override void Trigger(LocalNotificationInfo config)
		{
			long elapsedSeconds = AfkRewardsService.GetElapsedSeconds();
			long num = 43200L - elapsedSeconds;
			if (num <= 0L)
			{
				return;
			}
			DateTime scheduleTime = DateTime.Now.AddSeconds((double)num);
			string text = I2L.SafeGet(config.messageKey, null, null);
			if (!text.IsOk())
			{
				return;
			}
			if (LocalPushNotification.Schedule(Application.productName, text, scheduleTime))
			{
				Debug.Log("[Local Notification] Schedule noti: " + scheduleTime.ToString() + " - " + text);
			}
		}
	}
}
