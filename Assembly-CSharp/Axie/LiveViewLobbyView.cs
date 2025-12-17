using System;
using AxieCore.Singleton;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CD6 RID: 3286
	public class LiveViewLobbyView : BaseUIView
	{
		// Token: 0x060072EF RID: 29423 RVA: 0x000FC834 File Offset: 0x000FAA34
		protected override void OnBeforeShow(object initData)
		{
			ViewDataString viewDataString = initData as ViewDataString;
			this.remoteState = null;
			this.Init((viewDataString != null) ? viewDataString.Value : null);
		}

		// Token: 0x060072F0 RID: 29424 RVA: 0x000FC864 File Offset: 0x000FAA64
		private void Init(string userId)
		{
			this.streamerId = userId;
			this.messageText.SafeText(I2L.watch_live_view_confirm);
			this.okText.SafeText(I2L.ok);
			UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
			GameServerAPI.Dispatch(FluxActions.GetUserState(this.streamerId), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				this.remoteState = JsonConvert.DeserializeObject<RemoteStateData>(action.response, GameDefines.serializerSettings);
				if (this.remoteState == null || this.remoteState.playerID != this.streamerId)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.not_found, true, null, true);
					this.Hide();
					return;
				}
				if (!this.remoteState.isInGame())
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_friend_state, true, null, true);
					this.Hide();
				}
			});
		}

		// Token: 0x060072F1 RID: 29425 RVA: 0x000FC8D0 File Offset: 0x000FAAD0
		public void OnClickOk()
		{
			MatchMaker.WatchFriend(this.remoteState);
			this.Hide();
		}

		// Token: 0x060072F2 RID: 29426 RVA: 0x000FC8E3 File Offset: 0x000FAAE3
		public void OnClickCancel()
		{
			BattleConnector.instance.SendRequest(RequestJsons.CancelLiveView());
			this.Hide();
		}

		// Token: 0x0400302F RID: 12335
		public TextMeshProUGUI messageText;

		// Token: 0x04003030 RID: 12336
		public TextMeshProUGUI okText;

		// Token: 0x04003031 RID: 12337
		public Button okButton;

		// Token: 0x04003032 RID: 12338
		public Button cancelButton;

		// Token: 0x04003033 RID: 12339
		private RemoteStateData remoteState;

		// Token: 0x04003034 RID: 12340
		private string streamerId;
	}
}
