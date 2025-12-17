using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200117C RID: 4476
	public class UnlockCraftingRecipe_NotiTrigger : LocalNotificationTrigger
	{
		// Token: 0x0600863F RID: 34367 RVA: 0x00136EE6 File Offset: 0x001350E6
		protected override bool CanTrigger(LocalNotificationInfo config)
		{
			return config.triggerType == NotificationTrigger.UnlockCraftRecipe;
		}

		// Token: 0x06008640 RID: 34368 RVA: 0x00136EF4 File Offset: 0x001350F4
		protected override void Trigger(LocalNotificationInfo config)
		{
			foreach (RecipeMaterialInfo recipeMaterialInfo in CraftingService.GetRecipeMaterialInfos())
			{
				long num = CraftingService.GetSecondsToUnlockRecipe(recipeMaterialInfo) + config.delay;
				if (num > 0L)
				{
					string text = I2L.SafeGet(config.messageKey + "_" + recipeMaterialInfo.id, null, null);
					if (text.IsOk())
					{
						DateTime scheduleTime = DateTime.Now.AddSeconds((double)num);
						if (LocalPushNotification.Schedule(Application.productName, text, scheduleTime))
						{
							Debug.Log("[Local Notification] Schedule noti: " + scheduleTime.ToString() + " - " + text);
						}
					}
				}
			}
		}
	}
}
