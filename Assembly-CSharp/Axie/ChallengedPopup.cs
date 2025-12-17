using System;
using System.Collections;
using AxieCore.Singleton;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000BCE RID: 3022
	public class ChallengedPopup : BaseUIView
	{
		// Token: 0x06006D1A RID: 27930 RVA: 0x000E6A75 File Offset: 0x000E4C75
		protected override void OnBeforeShow(object initData)
		{
			MatchMaker.Pause(this);
			ChallengedPopup.ViewData viewData;
			if ((viewData = (ChallengedPopup.ViewData)initData) == null)
			{
				(viewData = new ChallengedPopup.ViewData()).challengerStateData = new RemoteStateData();
			}
			this.viewData = viewData;
		}

		// Token: 0x06006D1B RID: 27931 RVA: 0x000E6AA0 File Offset: 0x000E4CA0
		protected override void OnShown()
		{
			base.OnShown();
			if (ClientData.CommonData.GetActiveTeamId() <= 0)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.no_team_to_play, true, null, true);
				this.Hide();
				return;
			}
			if (!this.viewData.challengerStateData.data.friendID.IsNullOrEmpty())
			{
				AddressBookStateCache.GetProfile(this.viewData.challengerStateData.data.friendID, delegate(IProfileData profile)
				{
					this.challengeTxt.SafeText(I2L.friend_challenge_you_to_battle.Replace("{name}", (profile != null) ? profile.name : null));
					this.nameTxt.SafeText((profile != null) ? profile.name : null);
					this.avatarView.Setup(profile);
				});
			}
			base.StartCoroutine("WaitForState");
		}

		// Token: 0x06006D1C RID: 27932 RVA: 0x000E6B30 File Offset: 0x000E4D30
		public void OnOKButtonClicked()
		{
			MatchMaker instance = UnitySingleton<MatchMaker>.instance;
			if (instance.CheckBannedAccount() || instance.CheckBannedAxie() || instance.CheckUsedExpireRuneCharm())
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_team, true, null, true);
				this.Hide();
				return;
			}
			int currentTeam = ClientData.CommonData.CurrentTeam;
			GameServerAPI.Dispatch(FluxActions.ConfirmChallenge(true, currentTeam), delegate(FluxAction action)
			{
				this.GetMyState();
			});
		}

		// Token: 0x06006D1D RID: 27933 RVA: 0x000E6BA0 File Offset: 0x000E4DA0
		public void OnCancelButtonClicked()
		{
			int currentTeam = ClientData.CommonData.CurrentTeam;
			GameServerAPI.Dispatch(FluxActions.ConfirmChallenge(false, currentTeam), delegate(FluxAction action)
			{
				this.GetMyState();
			});
		}

		// Token: 0x06006D1E RID: 27934 RVA: 0x000E6BD0 File Offset: 0x000E4DD0
		private IEnumerator WaitForState()
		{
			WaitForSeconds wait = new WaitForSeconds(2f);
			for (;;)
			{
				this.GetMyState();
				yield return wait;
			}
			yield break;
		}

		// Token: 0x06006D1F RID: 27935 RVA: 0x000E6BDF File Offset: 0x000E4DDF
		private void GetMyState()
		{
			GameServerAPI.Dispatch(FluxActions.GetMyState(), delegate(FluxAction action)
			{
				if (this == null || base.gameObject == null)
				{
					return;
				}
				if (action.error == null)
				{
					RemoteStateData remoteStateData = JsonConvert.DeserializeObject<RemoteStateData>(action.response);
					if (remoteStateData == null)
					{
						this.Hide();
						return;
					}
					if (remoteStateData.state == "queued")
					{
						base.StopCoroutine("WaitForState");
						MatchMaker.LoadBattleScene(remoteStateData);
						return;
					}
					if (remoteStateData.state == "idle")
					{
						this.Hide();
					}
				}
			});
		}

		// Token: 0x04002C4A RID: 11338
		[SerializeField]
		private TextMeshProUGUI challengeTxt;

		// Token: 0x04002C4B RID: 11339
		[SerializeField]
		private TextMeshProUGUI nameTxt;

		// Token: 0x04002C4C RID: 11340
		[SerializeField]
		private UserAvatarView avatarView;

		// Token: 0x04002C4D RID: 11341
		private ChallengedPopup.ViewData viewData;

		// Token: 0x02000BCF RID: 3023
		public class ViewData
		{
			// Token: 0x04002C4E RID: 11342
			public RemoteStateData challengerStateData;
		}
	}
}
