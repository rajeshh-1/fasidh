using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200117B RID: 4475
	public class RecurringTime_NotiTrigger : LocalNotificationTrigger
	{
		// Token: 0x0600863B RID: 34363 RVA: 0x00136E16 File Offset: 0x00135016
		protected override bool CanTrigger(LocalNotificationInfo config)
		{
			return config.triggerType == NotificationTrigger.RecurringTime;
		}

		// Token: 0x0600863C RID: 34364 RVA: 0x00136E24 File Offset: 0x00135024
		protected override void Trigger(LocalNotificationInfo config)
		{
			string text = I2L.SafeGet(config.messageKey, null, null);
			if (!text.IsOk())
			{
				return;
			}
			DateTime dateTime = config.dateTime;
			DateTime dateTime2 = this.Now(config.timeKind);
			if (dateTime < dateTime2)
			{
				double totalSeconds = config.ConvertedTimeSpan.TotalSeconds;
				double num = Math.Ceiling((dateTime2 - dateTime).TotalSeconds / totalSeconds);
				dateTime = dateTime.AddSeconds(num * totalSeconds);
			}
			if (config.timeKind == DateTimeKind.Utc)
			{
				dateTime = dateTime.ToLocalTime();
			}
			if (LocalPushNotification.Schedule(Application.productName, text, dateTime))
			{
				Debug.Log("[Local Notification] Schedule noti: " + dateTime.ToString() + " - " + text);
			}
		}

		// Token: 0x0600863D RID: 34365 RVA: 0x00136ED5 File Offset: 0x001350D5
		private DateTime Now(DateTimeKind timeKind)
		{
			if (timeKind == DateTimeKind.Utc)
			{
				return DateTime.UtcNow;
			}
			return DateTime.Now;
		}
	}
}
