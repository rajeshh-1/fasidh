using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000C04 RID: 3076
	public class HomeController : MonoBehaviour, IBaseLauncher
	{
		// Token: 0x06006E7D RID: 28285 RVA: 0x000EB864 File Offset: 0x000E9A64
		[Button]
		private void CheckAssetUpdateAsync()
		{
			HomeController.<CheckAssetUpdateAsync>d__1 <CheckAssetUpdateAsync>d__;
			<CheckAssetUpdateAsync>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<CheckAssetUpdateAsync>d__.<>4__this = this;
			<CheckAssetUpdateAsync>d__.<>1__state = -1;
			<CheckAssetUpdateAsync>d__.<>t__builder.Start<HomeController.<CheckAssetUpdateAsync>d__1>(ref <CheckAssetUpdateAsync>d__);
		}

		// Token: 0x06006E7E RID: 28286 RVA: 0x000EB89B File Offset: 0x000E9A9B
		private void Start()
		{
			BattleConnector.instance.SetOfflineMode(true);
			BattleConnector.instance.onRetryConfirm = new UnityAction<UnityAction>(HomeController.OnRetryConnectConfirm);
			this.isBusy = false;
		}

		// Token: 0x06006E7F RID: 28287 RVA: 0x000EB8C5 File Offset: 0x000E9AC5
		private static void OnRetryConnectConfirm(UnityAction callback)
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.network_error + "\n" + I2L.check_your_connection, I2L.retry, false, callback, true);
		}

		// Token: 0x06006E80 RID: 28288 RVA: 0x000EB8F3 File Offset: 0x000E9AF3
		private void Update()
		{
			this.OnUpdate_Input();
			this.OnUpdate_Deeplink();
		}

		// Token: 0x06006E81 RID: 28289 RVA: 0x000EB904 File Offset: 0x000E9B04
		private void OnUpdate_Input()
		{
			if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && Input.GetKeyDown(KeyCode.F))
			{
				UnitySingleton<UIManager>.instance.Show("Home/DirectConnectPlayers", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, true, null);
			}
		}

		// Token: 0x06006E82 RID: 28290 RVA: 0x000EB954 File Offset: 0x000E9B54
		private void OnUpdate_Deeplink()
		{
			string uriString;
			if (!Main.deepLinks.TryDequeue(out uriString))
			{
				return;
			}
			Dictionary<string, string> dictionary = (from q in new Uri(uriString).Query.Replace("?", "").Split('&', StringSplitOptions.None)
			select q.Split('=', StringSplitOptions.None)).ToDictionary((string[] k) => k[0], (string[] v) => v[1]);
			string a;
			dictionary.TryGetValue("f", out a);
			if (a == "rpl")
			{
				string battleUuid;
				dictionary.TryGetValue("q", out battleUuid);
				string userId;
				dictionary.TryGetValue("userId", out userId);
				this.RequestReplay(battleUuid, userId);
				return;
			}
			if (!(a == "lv"))
			{
				return;
			}
			string userId2;
			dictionary.TryGetValue("q", out userId2);
			this.RequestLiveView(userId2);
		}

		// Token: 0x06006E83 RID: 28291 RVA: 0x000EBA60 File Offset: 0x000E9C60
		[Button]
		private void RequestReplay(string battleUuid, string userId)
		{
			if (string.IsNullOrEmpty(battleUuid))
			{
				return;
			}
			bool enableV2 = HttpConstants.Current.common.enableBattleHistoryV2;
			string watch = I2L.watch;
			string message = I2L.confirm_watch_battle.Replace("{id}", battleUuid);
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.notice, message, false, watch, delegate(bool okay)
			{
				if (!okay)
				{
					return;
				}
				UnitySingleton<UIManager>.instance.ShowLoading("replay", -1f, null);
				if (enableV2)
				{
					BattleReplayController.RequestReplay_v2(battleUuid, delegate(bool valid, string errorMessage)
					{
						UnitySingleton<UIManager>.instance.HideLoading("replay");
						if (!valid)
						{
							UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, errorMessage, true, null, true);
						}
					});
					return;
				}
				BattleReplayController.RequestReplay(battleUuid, userId, delegate(bool valid, string errorMessage)
				{
					UnitySingleton<UIManager>.instance.HideLoading("replay");
					if (!valid)
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, errorMessage, true, null, true);
					}
				});
			}, true);
		}

		// Token: 0x06006E84 RID: 28292 RVA: 0x000EBAE0 File Offset: 0x000E9CE0
		[Button]
		private void RequestLiveView(string userId)
		{
			if (string.IsNullOrEmpty(userId))
			{
				return;
			}
			if (MatchMaker.stateType == "unknown" || MatchMaker.stateType == "idle")
			{
				MatchMaker.WaitForOK(() => UnitySingleton<MatchMaker>.InstanceExists && !UnitySingleton<MatchMaker>.instance.fetching && MatchMaker.stateType == "idle", () => !UnitySingleton<MatchMaker>.InstanceExists, delegate
				{
					UnitySingleton<UIManager>.instance.Show("Home/LiveViewLobby", LayerType.Popup, ViewTransitionType.Active, null, new ViewDataString(userId), LayerQueueType.Normal, "", 0.8f, false, null);
				}, 10, null);
				return;
			}
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_state, true, null, true);
		}

		// Token: 0x06006E85 RID: 28293 RVA: 0x000EBB98 File Offset: 0x000E9D98
		private void LateUpdate()
		{
			if (DateTime.UtcNow.ToUnixTimeMS() - FetchRemoteConfigJob.lastCheckRemoteConfigMS > (long)HttpConstants.Current.updateInterval && !this.isFetchingRemoteConfig)
			{
				this.isFetchingRemoteConfig = true;
				base.StartCoroutine(this.FetchRemoteConfig());
				this.CheckAssetUpdateAsync();
			}
		}

		// Token: 0x06006E86 RID: 28294 RVA: 0x000EBBE4 File Offset: 0x000E9DE4
		public static void AfterLinkAccount()
		{
			SignalHub.Emit<AccountLinkSignal>(new AccountLinkSignal());
			MatchMaker.Pause(null);
			HomeController.CleanBeforeLogout();
			HomeController.ForceToSplashScreen(new UnityAction(HomeController.CleanAfterLogout));
		}

		// Token: 0x06006E87 RID: 28295 RVA: 0x000EBC0C File Offset: 0x000E9E0C
		public static void AfterRegisterAccount(FluxActions.Type method)
		{
			SignalHub.Emit<UserRegisterSignal>(new UserRegisterSignal(GameServerAPI.LoginState.userID, method));
			MatchMaker.Pause(null);
			HomeController.CleanBeforeLogout();
			HomeController.ForceToSplashScreen(new UnityAction(HomeController.CleanAfterLogout));
		}

		// Token: 0x06006E88 RID: 28296 RVA: 0x000EBC3F File Offset: 0x000E9E3F
		public static void CleanBeforeLogout()
		{
			BattleConnector.instance.SetOfflineMode(true);
			UnitySingleton<StageManager>.instance.ClearAllStage();
			UnitySingleton<StageManager>.instance.PushStage(new HomeStage());
		}

		// Token: 0x06006E89 RID: 28297 RVA: 0x000EBC65 File Offset: 0x000E9E65
		public static void CleanAfterLogout()
		{
			HomeCentreView.CleanFetchTimes();
			GC.Collect();
		}

		// Token: 0x06006E8A RID: 28298 RVA: 0x000EBC74 File Offset: 0x000E9E74
		public static void Logout(Action callback = null)
		{
			SignalHub.Emit<UserLogoutSignal>(new UserLogoutSignal
			{
				userId = GameServerAPI.LoginState.userID
			});
			MatchMaker.Pause(null);
			HomeController.CleanBeforeLogout();
			UnitySingleton<UIManager>.instance.ShowLoading("logout", -1f, null);
			UnitySingleton<GameServerAPI>.instance.Logout(delegate
			{
				UnitySingleton<UIManager>.instance.HideLoading("logout");
				HomeController.ForceToSplashScreen(new UnityAction(HomeController.CleanAfterLogout));
				Action callback2 = callback;
				if (callback2 == null)
				{
					return;
				}
				callback2();
			});
		}

		// Token: 0x06006E8B RID: 28299 RVA: 0x000EBCDF File Offset: 0x000E9EDF
		public static void ForceToSplashScreen(UnityAction onComplete = null)
		{
			Main.LoadScene("Splash", onComplete);
		}

		// Token: 0x06006E8C RID: 28300 RVA: 0x000EBCEC File Offset: 0x000E9EEC
		[Button]
		public static void ForceToSplashScreenEditor()
		{
			Main.LoadScene("Splash", null);
		}

		// Token: 0x06006E8D RID: 28301 RVA: 0x000EBCF9 File Offset: 0x000E9EF9
		public IEnumerator FetchRemoteConfig()
		{
			yield return new FetchRemoteConfigJob(false).StartAndWait();
			if (GameServerAPI.RemoteConfigData.sm.isInMaintenance)
			{
				HomeController.ForceToSplashScreen(null);
			}
			if (GlobalFlags.ShouldUpdateToVersion(GameServerAPI.RemoteConfigData.GetCurrentVersionData().rver))
			{
				Log.Error("Update Client Version > Reload Splash", null);
				HomeController.ForceToSplashScreen(null);
			}
			this.isFetchingRemoteConfig = false;
			yield break;
		}

		// Token: 0x06006E8F RID: 28303 RVA: 0x0009324F File Offset: 0x0009144F
		bool IBaseLauncher.get_enabled()
		{
			return base.enabled;
		}

		// Token: 0x06006E90 RID: 28304 RVA: 0x00093257 File Offset: 0x00091457
		void IBaseLauncher.set_enabled(bool value)
		{
			base.enabled = value;
		}

		// Token: 0x06006E91 RID: 28305 RVA: 0x00093260 File Offset: 0x00091460
		string IBaseLauncher.get_name()
		{
			return base.name;
		}

		// Token: 0x04002D29 RID: 11561
		private bool _hasShowUpdate;

		// Token: 0x04002D2A RID: 11562
		private bool isBusy;

		// Token: 0x04002D2B RID: 11563
		private bool isFetchingRemoteConfig;
	}
}
