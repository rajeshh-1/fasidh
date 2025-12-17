using System;
using System.Collections;
using System.Linq;
using AxieCore.Singleton;
using EasyButtons;
using Newtonsoft.Json;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000A66 RID: 2662
	[UnitySingleton(UnitySingletonAttribute.Type.ExistsInScene, true, "", false, new string[]
	{

	})]
	public class MatchMaker : UnitySingleton<MatchMaker>
	{
		// Token: 0x060065BA RID: 26042 RVA: 0x000CD4F0 File Offset: 0x000CB6F0
		public bool CheckGiftedAxie()
		{
			TeamData teamData = GameServerAPI.TeamsState.Find(ClientData.CommonData.GetActiveTeamId());
			if (teamData == null)
			{
				return true;
			}
			if (!teamData.haveAxieLocked)
			{
				return false;
			}
			TeamMemberData teamMemberData = teamData.fighters.Find((TeamMemberData r) => r.IsLocked);
			string message;
			if (teamMemberData.playableAt == 0L)
			{
				string arg = I2L.SafeGet(teamMemberData.UnlockTime.ToString("MMMM"), teamMemberData.UnlockTime.ToString("MMMM"), null);
				message = I2L.content_notice_lock_axie.Replace("{time}", string.Format("{0} {1:d yyyy}", arg, teamMemberData.UnlockTime));
			}
			else
			{
				message = I2L.content_notice_lock_axie_playable_at.Replace("{time}", string.Format("{0:G}", teamMemberData.UnlockTime));
			}
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, message, true, null, true);
			return true;
		}

		// Token: 0x060065BB RID: 26043 RVA: 0x000CD5E8 File Offset: 0x000CB7E8
		public bool CheckBannedAxie()
		{
			TeamData teamData = GameServerAPI.TeamsState.Find(ClientData.CommonData.GetActiveTeamId());
			if (teamData == null)
			{
				return true;
			}
			if (!teamData.haveAxieBanned)
			{
				return false;
			}
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.content_notice_ban_axie_battle, true, null, true);
			return true;
		}

		// Token: 0x060065BC RID: 26044 RVA: 0x000CD634 File Offset: 0x000CB834
		public static bool IsAnyAxieBanned(int teamId)
		{
			TeamData teamData = GameServerAPI.TeamsState.Find(teamId);
			if (teamData != null && teamData.haveAxieBanned)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.content_notice_ban_axie_battle, true, null, true);
				return true;
			}
			return false;
		}

		// Token: 0x060065BD RID: 26045 RVA: 0x000CD674 File Offset: 0x000CB874
		public static bool IsAnyAxieLocked(int teamId)
		{
			TeamData teamData = GameServerAPI.TeamsState.Find(teamId);
			if (teamData != null && teamData.haveAxieLocked)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.content_notice_lock_axie_playable_at, true, null, true);
				return true;
			}
			return false;
		}

		// Token: 0x060065BE RID: 26046 RVA: 0x000CD6B3 File Offset: 0x000CB8B3
		public bool CheckBannedAccount()
		{
			if (GameServerAPI.ProfileState.banUntil.FromUnixTimeS() < DateTime.UtcNow)
			{
				return false;
			}
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.content_notice_ban_account_battle, true, null, true);
			return true;
		}

		// Token: 0x060065BF RID: 26047 RVA: 0x000CD6EC File Offset: 0x000CB8EC
		public bool CheckUsedExpireRuneCharm()
		{
			TeamData teamData = GameServerAPI.TeamsState.Find(ClientData.CommonData.GetActiveTeamId());
			if (teamData == null)
			{
				return false;
			}
			foreach (TeamMemberData teamMemberData in teamData.fighters)
			{
				AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(teamMemberData.Id);
				if (axieConfig != null && (axieConfig.IsUsingExpireCharm() || axieConfig.IsUsingExpireRune()))
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.content_notice_expire_rune_charm_battle, true, null, true);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060065C0 RID: 26048 RVA: 0x000CD798 File Offset: 0x000CB998
		public bool CheckDelegatingAxie()
		{
			TeamData teamData = GameServerAPI.TeamsState.Find(ClientData.CommonData.GetActiveTeamId());
			if (teamData == null)
			{
				return false;
			}
			foreach (TeamMemberData teamMemberData in teamData.fighters)
			{
				teamMemberData.ownership = DelegationUtils.GetMyAxieOwnership(teamMemberData.Id);
				if (teamMemberData.ownership != null && teamMemberData.IsDelegating())
				{
					WarningPopup.CreateActions().SetTitle(I2L.title_cannnot_play).SetMessage(I2L.text_team_contains_unavailable_axie).SetAction1(I2L.go_to_teams, delegate
					{
						Main.GoToFeaturePath("View:NewUI/MyTeam");
					}).Show();
					return true;
				}
			}
			return false;
		}

		// Token: 0x060065C1 RID: 26049 RVA: 0x000CD870 File Offset: 0x000CBA70
		public bool CheckExceedMaxMorphAxie()
		{
			TeamData teamData = GameServerAPI.TeamsState.Find(ClientData.CommonData.GetActiveTeamId());
			if (teamData == null)
			{
				return false;
			}
			bool flag = teamData.fighters.Any((TeamMemberData axie) => axie.IsExceedMaxMorph());
			if (flag)
			{
				WarningPopup.CreateActions().SetTitle(I2L.title_cannnot_play).SetMessage(I2L.text_team_contains_unavailable_axie).SetAction1(I2L.go_to_teams, delegate
				{
					Main.GoToFeaturePath("View:NewUI/MyTeam");
				}).Show();
			}
			return flag;
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x060065C2 RID: 26050 RVA: 0x000CD90B File Offset: 0x000CBB0B
		public static string stateType
		{
			get
			{
				return UnitySingleton<MatchMaker>.instance.remoteState.state;
			}
		}

		// Token: 0x060065C3 RID: 26051 RVA: 0x000CD91C File Offset: 0x000CBB1C
		private static void LockChecking()
		{
			MatchMaker.isLockCheck = true;
		}

		// Token: 0x060065C4 RID: 26052 RVA: 0x000CD924 File Offset: 0x000CBB24
		private static void UnlockChecking()
		{
			MatchMaker.isLockCheck = false;
		}

		// Token: 0x060065C5 RID: 26053 RVA: 0x000CD92C File Offset: 0x000CBB2C
		private void OnEnable()
		{
			MatchMaker.UnlockChecking();
			base.StartCoroutine("ScheduleCheckMyState");
		}

		// Token: 0x060065C6 RID: 26054 RVA: 0x000CD93F File Offset: 0x000CBB3F
		private void OnDisable()
		{
			base.StopCoroutine("ScheduleCheckMyState");
		}

		// Token: 0x060065C7 RID: 26055 RVA: 0x000CD94C File Offset: 0x000CBB4C
		private IEnumerator ScheduleCheckMyState()
		{
			yield return new WaitForSeconds(1f);
			for (;;)
			{
				if (!MatchMaker.isPaused() && !MatchMaker.isLockCheck)
				{
					this.GetMyState();
				}
				WaitForSeconds waitForSeconds = new WaitForSeconds((float)HttpConstants.Current.common.loadStateInterval);
				yield return waitForSeconds;
			}
			yield break;
		}

		// Token: 0x060065C8 RID: 26056 RVA: 0x000CD95C File Offset: 0x000CBB5C
		[Button]
		public void GetMyState()
		{
			if (this.fetching)
			{
				return;
			}
			LoginData loginState = GameServerAPI.LoginState;
			if (loginState.userID.IsNullOrEmpty() || loginState.accessToken.IsNullOrEmpty())
			{
				return;
			}
			this.fetching = true;
			GameServerAPI.Dispatch(FluxActions.GetMyState(), delegate(FluxAction action)
			{
				if (this == null || base.gameObject == null)
				{
					return;
				}
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
				else
				{
					this.remoteState = JsonConvert.DeserializeObject<RemoteStateData>(action.response);
					MatchMaker.OnGotRemoteState(this.remoteState);
				}
				this.fetching = false;
			});
		}

		// Token: 0x060065C9 RID: 26057 RVA: 0x000CD9B0 File Offset: 0x000CBBB0
		public static void OnGotRemoteState(RemoteStateData stateData)
		{
			string state = stateData.state;
			if (state == "viewing")
			{
				MatchMaker.OnLiveViewing(stateData);
				return;
			}
			if (state == "challenged")
			{
				MatchMaker.OnChallenged(stateData);
				return;
			}
			if (!(state == "challenging"))
			{
				if (!(state == "game_ending") && !(state == "idle") && (stateData.isInGame() || stateData.isInQueue()))
				{
					MatchMaker.LoadBattleScene(stateData);
				}
				return;
			}
			MatchMaker.OnChallenging(stateData);
		}

		// Token: 0x060065CA RID: 26058 RVA: 0x000CDA32 File Offset: 0x000CBC32
		private static void OnLiveViewing(RemoteStateData stateData)
		{
			if (ClientData.CommonData.GetActiveTeamId() <= 0)
			{
				return;
			}
			MatchMaker.LoadBattleScene(stateData);
		}

		// Token: 0x060065CB RID: 26059 RVA: 0x000CDA48 File Offset: 0x000CBC48
		private static void OnChallenged(RemoteStateData stateData)
		{
			if (ClientData.CommonData.GetActiveTeamId() <= 0)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.Show("Home/ChallengedPopup", LayerType.Popup, ViewTransitionType.Active, null, new ChallengedPopup.ViewData
			{
				challengerStateData = stateData
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060065CC RID: 26060 RVA: 0x000CDA90 File Offset: 0x000CBC90
		private static void OnChallenging(RemoteStateData stateData)
		{
			if (ClientData.CommonData.GetActiveTeamId() <= 0)
			{
				return;
			}
			ChallengingPopup.ViewData initData = new ChallengingPopup.ViewData
			{
				friendID = stateData.data.friendID,
				remoteState = stateData
			};
			UnitySingleton<UIManager>.instance.Show("Home/ChallengingPopup", LayerType.Popup, ViewTransitionType.Active, null, initData, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060065CD RID: 26061 RVA: 0x000CDAEC File Offset: 0x000CBCEC
		public static void Replay(BattleStage battleStage)
		{
			MatchMaker.WaitForOK(() => UnitySingleton<MatchMaker>.InstanceExists && !UnitySingleton<MatchMaker>.instance.fetching && MatchMaker.stateType == "idle", () => !UnitySingleton<MatchMaker>.InstanceExists, delegate
			{
				MatchMaker.LoadBattleScene(battleStage);
			}, 10, null);
		}

		// Token: 0x060065CE RID: 26062 RVA: 0x000CDB58 File Offset: 0x000CBD58
		private static void LoadBattleScene(FluxAction queueAction, RequestJson startBattle)
		{
			LoadingController.queueAction = queueAction;
			LoadingController.startBattle = startBattle;
			Main.LoadScene("Loading", null);
			MatchMaker.LockChecking();
		}

		// Token: 0x060065CF RID: 26063 RVA: 0x000CDB78 File Offset: 0x000CBD78
		public static void LoadBattleScene(RemoteStateData state)
		{
			if (((state != null) ? state.data : null) == null || string.IsNullOrEmpty(state.data.connection))
			{
				Debug.LogError("Invalid state.data: " + JsonConvert.SerializeObject(state));
				return;
			}
			LoadingController.stateData = state;
			Main.LoadScene("Loading", null);
			MatchMaker.LockChecking();
		}

		// Token: 0x060065D0 RID: 26064 RVA: 0x000CDBD1 File Offset: 0x000CBDD1
		private static void LoadBattleScene(BattleStage battleStage)
		{
			LoadingController.battleStage = battleStage;
			Main.LoadScene("Loading", null);
			MatchMaker.LockChecking();
		}

		// Token: 0x060065D1 RID: 26065 RVA: 0x000CDBEC File Offset: 0x000CBDEC
		public static void WaitForOK(Func<bool> funcIfOk, Func<bool> funcExit, Action thenRun, int timeout = 10, Action onTimeOut = null)
		{
			WaitForSeconds wait = new WaitForSeconds(1f);
			float duration = 0f;
			bool loadingShown = false;
			Runner.RunAfterCheck(() => UnitySingleton<MatchMaker>.InstanceExists, delegate
			{
				UnitySingleton<MatchMaker>.instance.StartCoroutine(base.<WaitForOK>g__run|0());
			}, null, (float)timeout, delegate
			{
				Action onTimeOut2 = onTimeOut;
				if (onTimeOut2 == null)
				{
					return;
				}
				onTimeOut2();
			});
		}

		// Token: 0x060065D2 RID: 26066 RVA: 0x000CDC8C File Offset: 0x000CBE8C
		private static bool isPaused()
		{
			return !(UnitySingleton<MatchMaker>.instance.pauser == null) && !(UnitySingleton<MatchMaker>.instance.pauser.gameObject == null) && UnitySingleton<MatchMaker>.instance.pauser.gameObject.activeInHierarchy;
		}

		// Token: 0x060065D3 RID: 26067 RVA: 0x000CDCDF File Offset: 0x000CBEDF
		public static void Pause(Component p)
		{
			Debug.Log("Match maker pause");
			if (!UnitySingleton<MatchMaker>.InstanceExists)
			{
				return;
			}
			if (MatchMaker.isPaused())
			{
				Debug.LogError("Already paused");
			}
			UnitySingleton<MatchMaker>.instance.pauser = p;
		}

		// Token: 0x060065D4 RID: 26068 RVA: 0x000CDD10 File Offset: 0x000CBF10
		public static void WatchFriend(RemoteStateData friendState)
		{
			if (!UnitySingleton<MatchMaker>.InstanceExists)
			{
				return;
			}
			MatchMaker.WaitForOK(() => UnitySingleton<MatchMaker>.InstanceExists && !UnitySingleton<MatchMaker>.instance.fetching && MatchMaker.stateType == "idle", () => !UnitySingleton<MatchMaker>.InstanceExists, delegate
			{
				if (!friendState.isInGame())
				{
					Log.Warning("Invalid friend state: " + friendState.state, null);
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_friend_state, true, null, true);
					return;
				}
				MatchMaker.LoadBattleScene(friendState);
			}, 10, null);
		}

		// Token: 0x060065D5 RID: 26069 RVA: 0x000CDD84 File Offset: 0x000CBF84
		public static void QueueTutorialPvE(int nodeID, int chapterID)
		{
			if (!UnitySingleton<MatchMaker>.InstanceExists)
			{
				return;
			}
			int teamID = ClientData.CommonData.GetActiveTeamId();
			if (teamID <= 0)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.no_team_to_play, true, null, true);
				return;
			}
			MatchMaker.WaitForOK(() => UnitySingleton<MatchMaker>.InstanceExists && !UnitySingleton<MatchMaker>.instance.fetching && MatchMaker.stateType == "idle", () => !UnitySingleton<MatchMaker>.InstanceExists, delegate
			{
				MatchMaker.LoadBattleScene(FluxActions.QueueTutorialPvE(nodeID, chapterID, teamID), RequestJsons.StartPvE());
			}, 20, null);
		}

		// Token: 0x060065D6 RID: 26070 RVA: 0x000CDE34 File Offset: 0x000CC034
		public static void QueuePvE(int nodeID, int level, int timeOut = 12, Action onCompleteWait = null)
		{
			int activeTeamId = ClientData.CommonData.GetActiveTeamId();
			MatchMaker.QueuePvE(nodeID, level, activeTeamId, timeOut, onCompleteWait);
		}

		// Token: 0x060065D7 RID: 26071 RVA: 0x000CDE58 File Offset: 0x000CC058
		public static void QueuePvE(int nodeID, int level, int teamID, int timeOut = 12, Action onCompleteWait = null)
		{
			if (!UnitySingleton<MatchMaker>.InstanceExists)
			{
				Action onCompleteWait2 = onCompleteWait;
				if (onCompleteWait2 == null)
				{
					return;
				}
				onCompleteWait2();
				return;
			}
			else if (teamID <= 0)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.no_team_to_play, true, null, true);
				Action onCompleteWait3 = onCompleteWait;
				if (onCompleteWait3 == null)
				{
					return;
				}
				onCompleteWait3();
				return;
			}
			else if (MatchMaker.IsAnyAxieLocked(teamID))
			{
				Action onCompleteWait4 = onCompleteWait;
				if (onCompleteWait4 == null)
				{
					return;
				}
				onCompleteWait4();
				return;
			}
			else if (UnitySingleton<MatchMaker>.instance.CheckBannedAccount() || UnitySingleton<MatchMaker>.instance.CheckBannedAxie() || UnitySingleton<MatchMaker>.instance.CheckUsedExpireRuneCharm())
			{
				Action onCompleteWait5 = onCompleteWait;
				if (onCompleteWait5 == null)
				{
					return;
				}
				onCompleteWait5();
				return;
			}
			else
			{
				GameMode gameMode;
				HttpConstants.Current.gameModeDictV2.TryGetValue("pve", out gameMode);
				if (gameMode != null)
				{
					bool checkGiftedAxie = gameMode.checkGiftedAxie;
				}
				if (gameMode.checkGiftedAxie && UnitySingleton<MatchMaker>.instance.CheckGiftedAxie())
				{
					return;
				}
				if (gameMode.checkDelegatingAxie && UnitySingleton<MatchMaker>.instance.CheckDelegatingAxie())
				{
					Action onCompleteWait6 = onCompleteWait;
					if (onCompleteWait6 == null)
					{
						return;
					}
					onCompleteWait6();
					return;
				}
				else if (gameMode.CheckExceedMaxMorphAxie && UnitySingleton<MatchMaker>.instance.CheckExceedMaxMorphAxie())
				{
					Action onCompleteWait7 = onCompleteWait;
					if (onCompleteWait7 == null)
					{
						return;
					}
					onCompleteWait7();
					return;
				}
				else
				{
					if (!UnitySingleton<MatchMaker>.InstanceExists)
					{
						return;
					}
					MatchMaker.WaitForOK(() => UnitySingleton<MatchMaker>.InstanceExists && !UnitySingleton<MatchMaker>.instance.fetching && MatchMaker.stateType == "idle", () => !UnitySingleton<MatchMaker>.InstanceExists, delegate
					{
						Action onCompleteWait8 = onCompleteWait;
						if (onCompleteWait8 != null)
						{
							onCompleteWait8();
						}
						MatchMaker.LoadBattleScene(FluxActions.QueuePvE(nodeID, level, teamID), RequestJsons.StartPvE());
					}, timeOut, delegate
					{
						Action onCompleteWait8 = onCompleteWait;
						if (onCompleteWait8 == null)
						{
							return;
						}
						onCompleteWait8();
					});
					return;
				}
			}
		}

		// Token: 0x060065D8 RID: 26072 RVA: 0x000CE00C File Offset: 0x000CC20C
		public static void QueueMode(GameMode gameMode, int timeOut = 12, Action onCompleteWait = null)
		{
			if (!UnitySingleton<MatchMaker>.InstanceExists)
			{
				return;
			}
			int teamID = ClientData.CommonData.GetActiveTeamId();
			if (teamID <= 0)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.no_team_to_play, true, null, true);
				return;
			}
			if (UnitySingleton<MatchMaker>.instance.CheckBannedAccount() || UnitySingleton<MatchMaker>.instance.CheckBannedAxie() || UnitySingleton<MatchMaker>.instance.CheckUsedExpireRuneCharm())
			{
				return;
			}
			if (gameMode.checkGiftedAxie && UnitySingleton<MatchMaker>.instance.CheckGiftedAxie())
			{
				return;
			}
			if (gameMode.checkDelegatingAxie && UnitySingleton<MatchMaker>.instance.CheckDelegatingAxie())
			{
				return;
			}
			if (gameMode.CheckExceedMaxMorphAxie && UnitySingleton<MatchMaker>.instance.CheckExceedMaxMorphAxie())
			{
				return;
			}
			if (!UnitySingleton<MatchMaker>.InstanceExists)
			{
				return;
			}
			MatchMaker.WaitForOK(() => UnitySingleton<MatchMaker>.InstanceExists && !UnitySingleton<MatchMaker>.instance.fetching && MatchMaker.stateType == "idle", () => !UnitySingleton<MatchMaker>.InstanceExists, delegate
			{
				Action onCompleteWait2 = onCompleteWait;
				if (onCompleteWait2 != null)
				{
					onCompleteWait2();
				}
				MatchMaker.LoadBattleScene(FluxActions.QueueMode(gameMode.stateMode, teamID), RequestJsons.StartMode(gameMode.startMessage));
			}, timeOut, delegate
			{
				Action onCompleteWait2 = onCompleteWait;
				if (onCompleteWait2 == null)
				{
					return;
				}
				onCompleteWait2();
			});
		}

		// Token: 0x060065D9 RID: 26073 RVA: 0x000CE140 File Offset: 0x000CC340
		public static void ChallengeFriend(string friendId)
		{
			if (!UnitySingleton<MatchMaker>.InstanceExists)
			{
				return;
			}
			if (ClientData.CommonData.GetActiveTeamId() <= 0)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.no_team_to_play, true, null, true);
				return;
			}
			if (UnitySingleton<MatchMaker>.instance.CheckBannedAccount() || UnitySingleton<MatchMaker>.instance.CheckBannedAxie() || UnitySingleton<MatchMaker>.instance.CheckUsedExpireRuneCharm())
			{
				return;
			}
			if (UnitySingleton<MatchMaker>.instance.CheckDelegatingAxie() && UnitySingleton<MatchMaker>.instance.CheckExceedMaxMorphAxie())
			{
				return;
			}
			MatchMaker.WaitForOK(() => UnitySingleton<MatchMaker>.InstanceExists && !UnitySingleton<MatchMaker>.instance.fetching && MatchMaker.stateType == "idle", () => !UnitySingleton<MatchMaker>.InstanceExists, delegate
			{
				ChallengingPopup.ViewData initData = new ChallengingPopup.ViewData
				{
					friendID = friendId,
					remoteState = UnitySingleton<MatchMaker>.instance.remoteState
				};
				UnitySingleton<UIManager>.instance.Show("Home/ChallengingPopup", LayerType.Popup, ViewTransitionType.Active, null, initData, LayerQueueType.Normal, "", 0.8f, false, null);
			}, 10, null);
		}

		// Token: 0x040026FC RID: 9980
		public RemoteStateData remoteState = RemoteStateData.Unknown();

		// Token: 0x040026FD RID: 9981
		public bool fetching;

		// Token: 0x040026FE RID: 9982
		private static bool isLockCheck;

		// Token: 0x040026FF RID: 9983
		public Component pauser;
	}
}
