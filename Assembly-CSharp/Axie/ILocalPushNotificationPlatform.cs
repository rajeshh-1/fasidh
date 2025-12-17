using System;

namespace Axie
{
	// Token: 0x02001179 RID: 4473
	public interface ILocalPushNotificationPlatform
	{
		// Token: 0x06008635 RID: 34357
		void Init();

		// Token: 0x06008636 RID: 34358
		void ClearAllNotifications();

		// Token: 0x06008637 RID: 34359
		void ScheduleNotification(string title, string message, DateTime scheduleTime);
	}
}
