using System;
using AxieCore.Singleton;
using Core;
using UIManagement;

namespace Axie
{
	// Token: 0x020008D1 RID: 2257
	public class JugglingConfirmPopup : BaseUIView
	{
		// Token: 0x06006027 RID: 24615 RVA: 0x000B9EAC File Offset: 0x000B80AC
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			if (initData != null)
			{
				this._viewData = (JugglingConfirmPopup.ViewData)initData;
				this._callback = this._viewData.callback;
			}
		}

		// Token: 0x06006028 RID: 24616 RVA: 0x000B9ED5 File Offset: 0x000B80D5
		public void OnClick_Ok()
		{
			this.Hide();
			UserFeatureMarkerData userFeatureMarkerData = Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null);
			userFeatureMarkerData.lastShownJugglingDay = (long)JugglingConfirmPopup.Today;
			userFeatureMarkerData.MarkDirty();
			Action callback = this._callback;
			if (callback == null)
			{
				return;
			}
			callback();
		}

		// Token: 0x06006029 RID: 24617 RVA: 0x000B9F0C File Offset: 0x000B810C
		public static void TryToShow(Action callback = null)
		{
			bool flag = ClientData.Progression.tutorial != 1;
			if (JugglingConfirmPopup.IsNextDay && flag && HttpConstants.Current.common.enableJugglingPolicy)
			{
				UnitySingleton<UIManager>.instance.Show("JugglingConfirmPopup", LayerType.Popup, ViewTransitionType.Active, null, new JugglingConfirmPopup.ViewData
				{
					callback = callback
				}, LayerQueueType.Normal, "", 0.8f, false, null);
			}
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x0600602A RID: 24618 RVA: 0x000B9F74 File Offset: 0x000B8174
		private static int Today
		{
			get
			{
				return (int)(DateTime.Now.Ticks / 864000000000L);
			}
		}

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x0600602B RID: 24619 RVA: 0x000B9F9C File Offset: 0x000B819C
		private static bool IsNextDay
		{
			get
			{
				UserFeatureMarkerData userFeatureMarkerData = Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null);
				return (long)JugglingConfirmPopup.Today > userFeatureMarkerData.lastShownJugglingDay;
			}
		}

		// Token: 0x04002116 RID: 8470
		private JugglingConfirmPopup.ViewData _viewData;

		// Token: 0x04002117 RID: 8471
		private Action _callback;

		// Token: 0x020008D2 RID: 2258
		public class ViewData
		{
			// Token: 0x04002118 RID: 8472
			public Action callback;
		}
	}
}
