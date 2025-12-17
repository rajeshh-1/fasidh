using System;
using System.Collections;
using AxieCore.Singleton;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A61 RID: 2657
	public class ChallengingPopup : BaseUIView
	{
		// Token: 0x060065A8 RID: 26024 RVA: 0x000CD17F File Offset: 0x000CB37F
		protected override void OnBeforeShow(object initData)
		{
			MatchMaker.Pause(this);
			this.viewData = (ChallengingPopup.ViewData)initData;
		}

		// Token: 0x060065A9 RID: 26025 RVA: 0x000CD194 File Offset: 0x000CB394
		protected override void OnShown()
		{
			this.buttonCancel.SafeInteractable(false);
			int activeTeamId = ClientData.CommonData.GetActiveTeamId();
			if (activeTeamId <= 0)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.no_team_to_play, true, null, true);
				this.Hide();
				return;
			}
			AddressBookStateCache.GetProfile(this.viewData.friendID, delegate(IProfileData profile)
			{
				if (profile == null)
				{
					profile = new ProfileData
					{
						userID = this.viewData.friendID,
						name = "Someone"
					};
				}
				string text = I2L.wait_for_friend_challenge_response.Replace("{name}", (profile != null) ? profile.name : null);
				this.messageTxt.SafeText(text);
				this.avatarView.Setup(profile);
			});
			if (this.viewData.remoteState == null || this.viewData.remoteState.state == "idle")
			{
				GameServerAPI.Dispatch(FluxActions.ChallengeFriend(activeTeamId, this.viewData.friendID), delegate(FluxAction action)
				{
					if (action.error == null)
					{
						base.StartCoroutine(this.WaitingForFriend());
						return;
					}
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					this.Hide();
				});
				return;
			}
			RemoteStateData remoteState = this.viewData.remoteState;
			if (remoteState != null && remoteState.state == "challenging")
			{
				base.StartCoroutine(this.WaitingForFriend());
				return;
			}
			Log.Error("Invalid state: " + JsonConvert.SerializeObject(this.viewData.remoteState), null);
			this.Hide();
		}

		// Token: 0x060065AA RID: 26026 RVA: 0x000CD298 File Offset: 0x000CB498
		private IEnumerator WaitingForFriend()
		{
			this.buttonCancel.SafeInteractable(true);
			bool shouldQuit = false;
			WaitForSeconds wait = new WaitForSeconds(2f);
			do
			{
				yield return wait;
				GameServerAPI.Dispatch(FluxActions.GetMyState(), delegate(FluxAction action)
				{
					if (this == null || this.gameObject == null)
					{
						return;
					}
					if (action.error == null)
					{
						RemoteStateData remoteStateData = JsonConvert.DeserializeObject<RemoteStateData>(action.response);
						if (remoteStateData == null)
						{
							shouldQuit = true;
							this.Hide();
							return;
						}
						if (remoteStateData.state == "queued")
						{
							shouldQuit = true;
							MatchMaker.LoadBattleScene(remoteStateData);
							this.buttonCancel.SafeInteractable(false);
							return;
						}
						if (remoteStateData.state == "idle")
						{
							shouldQuit = true;
							this.Hide();
						}
					}
				});
			}
			while (!shouldQuit);
			yield break;
		}

		// Token: 0x060065AB RID: 26027 RVA: 0x000CD2A7 File Offset: 0x000CB4A7
		public void OnClickCancel()
		{
			GameServerAPI.Dispatch(FluxActions.CancelChallenge(), delegate(FluxAction action)
			{
				if (action.error == null)
				{
					this.Hide();
				}
			});
		}

		// Token: 0x040026EF RID: 9967
		[SerializeField]
		private UserAvatarView avatarView;

		// Token: 0x040026F0 RID: 9968
		[SerializeField]
		private Button buttonCancel;

		// Token: 0x040026F1 RID: 9969
		[SerializeField]
		private TextMeshProUGUI messageTxt;

		// Token: 0x040026F2 RID: 9970
		private ChallengingPopup.ViewData viewData;

		// Token: 0x02000A62 RID: 2658
		public class ViewData
		{
			// Token: 0x040026F3 RID: 9971
			public RemoteStateData remoteState;

			// Token: 0x040026F4 RID: 9972
			public string friendID;
		}
	}
}
