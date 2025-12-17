using System;
using System.Collections.Generic;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000BBB RID: 3003
	public class HomeEventDaily : MonoBehaviour
	{
		// Token: 0x06006CE5 RID: 27877 RVA: 0x000E6193 File Offset: 0x000E4393
		private void Awake()
		{
			this.itemTemplate.SafeActive(false);
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.OnLocalizationChanged));
			GameServerAPI.RegisterStateChangeEvent<UserDailyEventResponseData>(new Action<UserDailyEventResponseData, UserDailyEventResponseData>(this.OnChangeDataListItem));
		}

		// Token: 0x06006CE6 RID: 27878 RVA: 0x000E61C3 File Offset: 0x000E43C3
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.OnLocalizationChanged));
			GameServerAPI.UnregisterStateChangeEvent<UserDailyEventResponseData>(new Action<UserDailyEventResponseData, UserDailyEventResponseData>(this.OnChangeDataListItem));
		}

		// Token: 0x06006CE7 RID: 27879 RVA: 0x000E61F0 File Offset: 0x000E43F0
		private void OnLocalizationChanged(LocalizationUpdateSignal _ = null)
		{
			foreach (EventDailyItem eventDailyItem in this.listItem)
			{
				eventDailyItem.RefreshLocalize();
			}
		}

		// Token: 0x06006CE8 RID: 27880 RVA: 0x000E6240 File Offset: 0x000E4440
		private void OnChangeDataListItem(UserDailyEventResponseData oldData, UserDailyEventResponseData newData)
		{
			this.InitListEventDaily();
		}

		// Token: 0x06006CE9 RID: 27881 RVA: 0x000072EE File Offset: 0x000054EE
		private void InitListEventDaily()
		{
		}

		// Token: 0x04002C19 RID: 11289
		[SerializeField]
		private EventDailyItem itemTemplate;

		// Token: 0x04002C1A RID: 11290
		private List<EventDailyItem> listItem = new List<EventDailyItem>();
	}
}
