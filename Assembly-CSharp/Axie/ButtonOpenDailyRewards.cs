using System;
using System.Collections.Generic;
using Core;
using Home.Rewards;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011CB RID: 4555
	public class ButtonOpenDailyRewards : MonoBehaviour
	{
		// Token: 0x0600877D RID: 34685 RVA: 0x0013B47D File Offset: 0x0013967D
		private void OnValidate()
		{
			if (this.button == null)
			{
				this.button = base.GetComponent<Button>();
			}
		}

		// Token: 0x0600877E RID: 34686 RVA: 0x0013B49C File Offset: 0x0013969C
		private void Awake()
		{
			if (this.button == null)
			{
				this.button = base.GetComponent<Button>();
			}
			if (this.button != null)
			{
				this.button.onClick.AddListener(new UnityAction(this.OnClick));
			}
		}

		// Token: 0x0600877F RID: 34687 RVA: 0x0013B4ED File Offset: 0x001396ED
		private void Start()
		{
			this.CheckEvents();
		}

		// Token: 0x06008780 RID: 34688 RVA: 0x0013B4F8 File Offset: 0x001396F8
		private void CheckEvents()
		{
			List<DailyLoginInfoItem> listEventDailyDataAvailable = DailyEventService.GetListEventDailyDataAvailable();
			List<int> eventIds = Locator<AxieCheckinSystem>.Instance.EventIds;
			bool flag = !listEventDailyDataAvailable.IsNullOrEmpty<DailyLoginInfoItem>();
			bool flag2 = !eventIds.IsNullOrEmpty<int>();
			base.gameObject.SafeActive(flag || flag2);
		}

		// Token: 0x06008781 RID: 34689 RVA: 0x0013B536 File Offset: 0x00139736
		private void OnClick()
		{
			DailyRewards.ShowPopup(this.mode, null);
		}

		// Token: 0x0400401C RID: 16412
		[SerializeField]
		private Button button;

		// Token: 0x0400401D RID: 16413
		[SerializeField]
		private DailyRewards.ShowMode mode;
	}
}
