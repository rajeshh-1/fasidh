using System;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AF3 RID: 2803
	public class HauntedHouseRuleView : BaseUIView
	{
		// Token: 0x060068B2 RID: 26802 RVA: 0x000D8E7C File Offset: 0x000D707C
		public static void TryShowPopup(Action closeCallback)
		{
			if (!Locators.DataSystem.Get<UserFeatureMarkerData>(null).hasSeenHauntedHouseRule)
			{
				UnitySingleton<UIManager>.instance.Show("NewUI/HauntedHouseRule", LayerType.Popup, ViewTransitionType.Active, delegate(BaseUIView view)
				{
					(view as HauntedHouseRuleView)._closeCallback = closeCallback;
				}, null, LayerQueueType.Normal, "", 0.8f, false, null);
				return;
			}
			Action closeCallback2 = closeCallback;
			if (closeCallback2 == null)
			{
				return;
			}
			closeCallback2();
		}

		// Token: 0x060068B3 RID: 26803 RVA: 0x000D8EE4 File Offset: 0x000D70E4
		private void Awake()
		{
			this._btnLetgo.SetClickListener(new UnityAction(this.OnClick_Ok));
			this._btnClose.SetClickListener(new UnityAction(this.OnClick_Close));
		}

		// Token: 0x060068B4 RID: 26804 RVA: 0x000107B1 File Offset: 0x0000E9B1
		private void OnClick_Close()
		{
			this.Hide();
		}

		// Token: 0x060068B5 RID: 26805 RVA: 0x000D8F14 File Offset: 0x000D7114
		private void OnClick_Ok()
		{
			if (this._tglDontShow.isOn)
			{
				UserFeatureMarkerData userFeatureMarkerData = Locators.DataSystem.Get<UserFeatureMarkerData>(null);
				userFeatureMarkerData.hasSeenHauntedHouseRule = true;
				userFeatureMarkerData.MarkDirty();
			}
			Action closeCallback = this._closeCallback;
			if (closeCallback != null)
			{
				closeCallback();
			}
			this.Hide();
		}

		// Token: 0x040029B4 RID: 10676
		[SerializeField]
		private Toggle _tglDontShow;

		// Token: 0x040029B5 RID: 10677
		[SerializeField]
		private Button _btnLetgo;

		// Token: 0x040029B6 RID: 10678
		[SerializeField]
		private Button _btnClose;

		// Token: 0x040029B7 RID: 10679
		private Action _closeCallback;
	}
}
