using System;

namespace Axie
{
	// Token: 0x0200117A RID: 4474
	public static class LocalPushNotification
	{
		// Token: 0x06008638 RID: 34360 RVA: 0x00136DCF File Offset: 0x00134FCF
		public static void Init()
		{
			ILocalPushNotificationPlatform localPushNotificationPlatform = LocalPushNotification.platform;
			if (localPushNotificationPlatform == null)
			{
				return;
			}
			localPushNotificationPlatform.Init();
		}

		// Token: 0x06008639 RID: 34361 RVA: 0x00136DE0 File Offset: 0x00134FE0
		public static void ClearAllNotifications()
		{
			ILocalPushNotificationPlatform localPushNotificationPlatform = LocalPushNotification.platform;
			if (localPushNotificationPlatform == null)
			{
				return;
			}
			localPushNotificationPlatform.ClearAllNotifications();
		}

		// Token: 0x0600863A RID: 34362 RVA: 0x00136DF1 File Offset: 0x00134FF1
		public static bool Schedule(string title, string message, DateTime scheduleTime)
		{
			if (scheduleTime <= DateTime.Now)
			{
				return false;
			}
			ILocalPushNotificationPlatform localPushNotificationPlatform = LocalPushNotification.platform;
			if (localPushNotificationPlatform != null)
			{
				localPushNotificationPlatform.ScheduleNotification(title, message, scheduleTime);
			}
			return true;
		}

		// Token: 0x04003F30 RID: 16176
		private static ILocalPushNotificationPlatform platform;
	}
}
