using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Axie.Tutorial;
using AxieCore.Singleton;
using Core;
using Home.RoguelikePVE;
using Origin.State;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000B4B RID: 2891
	public class HomeBoostrap : BaseBoostrapScene
	{
		// Token: 0x06006ADF RID: 27359 RVA: 0x000E0534 File Offset: 0x000DE734
		private void Awake()
		{
			UnitySingleton<TokenRefresher>.TouchInstance();
			UnitySingleton<PointerLogger>.TouchInstance();
			UnitySingleton<PubNubService>.instance.InitializePubNub();
			this.Init();
		}

		// Token: 0x06006AE0 RID: 27360 RVA: 0x000E0550 File Offset: 0x000DE750
		protected override IBaseLauncher[] GetLauncherGameObjects()
		{
			return this.launchers.ToArray();
		}

		// Token: 0x06006AE1 RID: 27361 RVA: 0x000E0560 File Offset: 0x000DE760
		protected override void Init()
		{
			base.Init();
			this.launchers = new List<IBaseLauncher>(UnityEngine.Object.FindObjectsOfType<MonoBehaviour>().OfType<IBaseLauncher>());
			UnitySingleton<UIManager>.instance.Init(base.gameObject.GetComponent<UIResourcesLoader>());
			HomeBoostrap.LogAnalytic();
			HomeBoostrap.AddInitalJobs();
			base.StartCoroutine(base.LoadProcess());
			HomeBGMusicConfig homeBGMusicConfig = Locators.DataSystem.Get<HomeBGMusicConfig>(null);
			UnitySingleton<AudioManager>.instance.PlayMusic(homeBGMusicConfig.music, false);
		}

		// Token: 0x06006AE2 RID: 27362 RVA: 0x000E05D4 File Offset: 0x000DE7D4
		private static void LogAnalytic()
		{
			BattleStage lastStageAs = UnitySingleton<StageManager>.instance.GetLastStageAs<BattleStage>();
			if (lastStageAs != null)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "match_ended"));
				IBattleGameInfo battleInfo = lastStageAs.battleInfo;
				BattleState battleState = (battleInfo != null) ? battleInfo.battleState : null;
				if (battleState == null)
				{
					return;
				}
				if (battleState.PveNodeId.IsSome)
				{
					SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "stage"));
					return;
				}
			}
			else
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "login"));
			}
		}

		// Token: 0x06006AE3 RID: 27363 RVA: 0x000E0650 File Offset: 0x000DE850
		private static void AddInitalJobs()
		{
			HomeJobSystem.AddJob(new System.Action(HomeBoostrap.JobShowHomeCenter), HomeJobPriority.ShowHomeCentre);
			HomeJobSystem.AddJob(TutorialTrigger.JobCheckAndShow(0.3f), HomeJobPriority.FirstTutorial, true);
			HomeJobSystem.AddJob(HomeBoostrap.JobShowDailyReward(), HomeJobPriority.ShowDailyReward, true);
			HomeJobSystem.AddJob(HomeBoostrap.JobShowBlessings(), HomeJobPriority.ShowBlessings, true);
			if (!HomeBoostrap._checkUnquipAll)
			{
				HomeBoostrap._checkUnquipAll = true;
				HomeJobSystem.AddJob(HomeBoostrap.JobUnequipAllRuneCharm(), HomeJobPriority.UnequipAll, false);
			}
			HomeJobSystem.AddJob(HomeBoostrap.JobUnequipAllRuneCharm(), HomeJobPriority.UnequipAll, false);
			if (!HomeBoostrap.checkDelegatingUnequipRC)
			{
				HomeBoostrap.checkDelegatingUnequipRC = true;
				HomeJobSystem.AddJob(HomeBoostrap.JobShowDelegatingAxieUnequipRuneCharm(), HomeJobPriority.ShowUnequipRCFromDelegating, false);
			}
			if (HomeJobSystem.AnyJobWith(HomeJobPriority.ImproveTeam))
			{
				return;
			}
			GameStage lastStage = UnitySingleton<StageManager>.instance.lastStage;
			if (lastStage == null || !(lastStage is BattleStage))
			{
				return;
			}
			switch (lastStage.type)
			{
			case GameStage.StageType.BattlePvP:
			{
				HomeJobSystem.AddJob(HomeBoostrap.ShowPvPLobby(), HomeJobPriority.ShowLastViewInHome, false);
				PvPBattleStage pvPBattleStage = lastStage as PvPBattleStage;
				if (pvPBattleStage != null)
				{
					IBattleGameInfo battleInfo = pvPBattleStage.battleInfo;
					if (((battleInfo != null) ? battleInfo.battleType : null) == "gauntlet")
					{
						HomeJobSystem.AddJob(HomeBoostrap.ShowGauntletScreen(), HomeJobPriority.ShowLastViewInHome, false);
					}
				}
				break;
			}
			case GameStage.StageType.BattlePvE:
				HomeJobSystem.AddJob(HomeBoostrap.ShowRoguelikeNodes(), HomeJobPriority.ShowLastViewInHome, false);
				return;
			case GameStage.StageType.BattleReplay:
			{
				CardBattleReplayStage cardBattleReplayStage = lastStage as CardBattleReplayStage;
				if (cardBattleReplayStage != null)
				{
					string battleType = cardBattleReplayStage.replay.InitiateLog.BattleInfo.BattleType;
					if (!BattleType.isTutorial(battleType))
					{
						if (BattleType.IsPvE(battleType))
						{
							HomeJobSystem.AddJob(HomeBoostrap.ShowRoguelikeNodes(), HomeJobPriority.ShowLastViewInHome, false);
						}
						else
						{
							HomeJobSystem.AddJob(HomeBoostrap.ShowPvPLobby(), HomeJobPriority.ShowLastViewInHome, false);
						}
						HomeJobSystem.AddJob(HomeBoostrap.ShowMatchHistory(battleType == "pve"), HomeJobPriority.ShowLastViewInHome, false);
						return;
					}
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x06006AE4 RID: 27364 RVA: 0x000E07D3 File Offset: 0x000DE9D3
		// (set) Token: 0x06006AE5 RID: 27365 RVA: 0x000E07E5 File Offset: 0x000DE9E5
		private static long LastTimeShowBlessings
		{
			get
			{
				return Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null).lastShownBlessingDay;
			}
			set
			{
				UserFeatureMarkerData userFeatureMarkerData = Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null);
				userFeatureMarkerData.lastShownBlessingDay = value;
				userFeatureMarkerData.MarkDirty();
			}
		}

		// Token: 0x06006AE6 RID: 27366 RVA: 0x000E07FE File Offset: 0x000DE9FE
		private static IEnumerator JobShowBlessings()
		{
			if (!HttpConstants.Current.common.enableBlessings)
			{
				yield break;
			}
			if (HomeBoostrap.LastTimeShowBlessings.FromUnixTimeS().Date == DateTime.UtcNow.Date)
			{
				yield break;
			}
			if (BlessingService.shouldShowButton())
			{
				UnitySingleton<UIManager>.instance.Show("NewUI/Blessings", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
				HomeBoostrap.LastTimeShowBlessings = DateTime.UtcNow.ToUnixTimeS();
			}
			yield break;
		}

		// Token: 0x06006AE7 RID: 27367 RVA: 0x000E0806 File Offset: 0x000DEA06
		private static IEnumerator JobUnequipAllRuneCharm()
		{
			UnequipAllConfig unequipAllConfig = HttpConstants.Current.unequipAllConfig;
			UnequipAllConfig.Config unequipConfig = unequipAllConfig.GetActiveConfig();
			if (unequipConfig == null)
			{
				yield break;
			}
			if (ClientData.CommonData.hasRunUnequipAllIds.Contains(unequipConfig.id))
			{
				yield break;
			}
			List<AxieConfig> list = GameServerAPI.AxieConfigs.Items.ToList<AxieConfig>();
			List<FluxAction> list2 = new List<FluxAction>();
			foreach (AxieConfig axieConfig in list)
			{
				axieConfig.runes.Clear();
				axieConfig.charmPoints.Clear();
				list2.Add(FluxActions.UpsertAxieConfig(axieConfig.axieType, axieConfig.axieID, axieConfig));
			}
			UnitySingleton<UIManager>.instance.ShowLoading("", -1f, null);
			bool isRemoveCompleted = false;
			GameServerAPI.DispatchList(delegate(bool _)
			{
				isRemoveCompleted = true;
			}, list2.ToArray());
			ClientData.CommonData.hasRunUnequipAllIds.Add(unequipConfig.id);
			ClientData.Save(null);
			yield return new WaitUntil(() => isRemoveCompleted);
			UnitySingleton<UIManager>.instance.HideLoading("");
			string confirmText = string.Empty;
			if (unequipConfig.actionBtnPath.IsOk())
			{
				confirmText = (unequipConfig.actionBtnText.IsOk() ? I2L.SafeGet(unequipConfig.actionBtnText, null, null) : I2L.ok);
			}
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.SafeGet(unequipConfig.title, null, null), I2L.SafeGet(unequipConfig.content, null, null), true, confirmText, null, delegate(bool isOk)
			{
				if (isOk && !string.IsNullOrEmpty(unequipConfig.actionBtnPath))
				{
					Main.GoToFeaturePath(unequipConfig.actionBtnPath);
				}
			}, true);
			yield break;
		}

		// Token: 0x06006AE8 RID: 27368 RVA: 0x000E080E File Offset: 0x000DEA0E
		private static IEnumerator JobShowDailyReward()
		{
			if (HttpConstants.Current.featureSetting.IsHidden("feature_daily_rewards"))
			{
				yield break;
			}
			yield return new PreloadDailyEventDataJob().StartAndWait();
			yield return Runner.StartCoroutine(DailyEventService.GetUserDataDaily(), null);
			UserDailyEventData dailyEventAvailable = DailyEventService.GetDailyEventAvailable();
			if (dailyEventAvailable == null)
			{
				yield break;
			}
			bool viewed = false;
			UnitySingleton<UIManager>.instance.Show("Home/DailyReward", LayerType.Popup, ViewTransitionType.Active, null, new DailyRewardView.ViewData
			{
				config = DailyEventService.GetConfigDailyDataByEventId(dailyEventAvailable.eventId),
				userData = dailyEventAvailable
			}, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView baseUiView)
			{
				viewed = true;
			});
			yield return new WaitUntil(() => viewed);
			yield break;
		}

		// Token: 0x06006AE9 RID: 27369 RVA: 0x000E0818 File Offset: 0x000DEA18
		private static void JobShowHomeCenter()
		{
			UnitySingleton<UIManager>.instance.Show("Home/HomeCentre", LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0f, false, null);
		}

		// Token: 0x06006AEA RID: 27370 RVA: 0x000E0845 File Offset: 0x000DEA45
		private static IEnumerator ShowMatchHistory(bool isPvE)
		{
			if (isPvE)
			{
				MatchHistoryView.ShowPopupPvE();
			}
			else
			{
				MatchHistoryView.ShowPopupPvP();
			}
			yield return new WaitForSeconds(0.5f);
			yield break;
		}

		// Token: 0x06006AEB RID: 27371 RVA: 0x000E0854 File Offset: 0x000DEA54
		private static IEnumerator ShowPvPLobby()
		{
			if (ClientData.CommonData.IsEsportMode)
			{
				yield break;
			}
			UnitySingleton<UIManager>.instance.Show("PvP/PvPLobby", LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, delegate(IBaseUIView view)
			{
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_home", "lobby_arena"));
			});
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("lobby_arena", "lobby_home"));
			yield return new WaitForSeconds(0.5f);
			yield break;
		}

		// Token: 0x06006AEC RID: 27372 RVA: 0x000E085C File Offset: 0x000DEA5C
		private static IEnumerator ShowRoguelikeNodes()
		{
			PlayerStats.PveBattleStats pveBattleStats = GameServerAPI.PlayerStats.pveBattleStats;
			if (RoguelikeData.IsValidBattleStats(pveBattleStats))
			{
				RoguelikeMap.ShowPopup(pveBattleStats.level, pveBattleStats.pveStage);
			}
			else
			{
				RoguelikeLobby.ShowPopup();
			}
			yield return new WaitForSeconds(0.5f);
			yield break;
		}

		// Token: 0x06006AED RID: 27373 RVA: 0x000E0864 File Offset: 0x000DEA64
		private static IEnumerator ShowGauntletScreen()
		{
			UnitySingleton<UIManager>.instance.Show("PvP/GauntletView", LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
			yield break;
		}

		// Token: 0x06006AEE RID: 27374 RVA: 0x000E086C File Offset: 0x000DEA6C
		public static IEnumerator QueueNextPveMatch(int nodeId, int level)
		{
			HomeBoostrap.<>c__DisplayClass19_0 CS$<>8__locals1 = new HomeBoostrap.<>c__DisplayClass19_0();
			CS$<>8__locals1.finished = false;
			UnitySingleton<MatchMaker>.TouchInstance();
			if (!UnitySingleton<MatchMaker>.InstanceExists)
			{
				yield break;
			}
			MatchMaker.QueuePvE(nodeId, level, 15, new System.Action(CS$<>8__locals1.<QueueNextPveMatch>g__OnComplete|1));
			yield return new WaitUntil(() => CS$<>8__locals1.finished);
			yield break;
		}

		// Token: 0x06006AEF RID: 27375 RVA: 0x000E0882 File Offset: 0x000DEA82
		public static IEnumerator QueueNextRoguelike(int level, int nodeId)
		{
			HomeBoostrap.<>c__DisplayClass20_0 CS$<>8__locals1 = new HomeBoostrap.<>c__DisplayClass20_0();
			CS$<>8__locals1.finished = false;
			UnitySingleton<MatchMaker>.TouchInstance();
			if (!UnitySingleton<MatchMaker>.InstanceExists)
			{
				yield break;
			}
			MatchMaker.QueuePvE(nodeId, level, 15, new System.Action(CS$<>8__locals1.<QueueNextRoguelike>g__OnComplete|1));
			yield return new WaitUntil(() => CS$<>8__locals1.finished);
			yield break;
		}

		// Token: 0x06006AF0 RID: 27376 RVA: 0x000E0898 File Offset: 0x000DEA98
		public static IEnumerator QueueNextMatch(GameMode gameMode)
		{
			HomeBoostrap.<>c__DisplayClass21_0 CS$<>8__locals1 = new HomeBoostrap.<>c__DisplayClass21_0();
			CS$<>8__locals1.finished = false;
			UnitySingleton<MatchMaker>.TouchInstance();
			if (!UnitySingleton<MatchMaker>.InstanceExists)
			{
				yield break;
			}
			MatchMaker.QueueMode(gameMode, 15, new System.Action(CS$<>8__locals1.<QueueNextMatch>g__OnComplete|1));
			yield return new WaitUntil(() => CS$<>8__locals1.finished);
			yield break;
		}

		// Token: 0x06006AF1 RID: 27377 RVA: 0x000E08A7 File Offset: 0x000DEAA7
		public static IEnumerator ShowView(string viewName, object theInitData = null)
		{
			UnitySingleton<UIManager>.instance.Show(viewName, LayerType.Panel, ViewTransitionType.Active, null, theInitData, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
			yield return new WaitForSeconds(0.5f);
			yield break;
		}

		// Token: 0x06006AF2 RID: 27378 RVA: 0x000E08BD File Offset: 0x000DEABD
		public static IEnumerator JobShowDelegatingAxieUnequipRuneCharm()
		{
			List<AxieData> warningButNotNotifyAxies = ClientData.Delegation.GetWarningButNotNotifyAxies();
			if (warningButNotNotifyAxies.Count == 0)
			{
				yield break;
			}
			MyAxiesView.ViewData viewData = new MyAxiesView.ViewData();
			viewData.onSelectAxie = new Action<MyAxiesView, AxieData>(HomeBoostrap.OnAxieSelected);
			viewData.filter.GetRuleAndModify<AxieFilterByListAxies>().axies = warningButNotNotifyAxies;
			bool isDone = false;
			ClientData.Delegation.MarkAllAsNotified();
			ClientData.Save(null);
			UnityAction<IBaseUIView> <>9__2;
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.SafeGet("delegation_rc_remove_title", null, null), I2L.SafeGet("delegation_rc_remove_desc", null, null), true, I2L.SafeGet("delegation_rc_remove_view_list", null, null), null, delegate(bool isOk)
			{
				if (!isOk)
				{
					isDone = true;
					return;
				}
				UIManager instance = UnitySingleton<UIManager>.instance;
				string viewName = "NewUI/MyAxies";
				object viewData = viewData;
				UnityAction<IBaseUIView> onHidden;
				if ((onHidden = <>9__2) == null)
				{
					onHidden = (<>9__2 = delegate(IBaseUIView _)
					{
						isDone = true;
					});
				}
				instance.ShowPanel(viewName, viewData, onHidden, null);
			}, true);
			yield return new WaitUntil(() => isDone);
			yield break;
		}

		// Token: 0x06006AF3 RID: 27379 RVA: 0x000E08C5 File Offset: 0x000DEAC5
		private static void OnAxieSelected(MyAxiesView _, AxieData axieData)
		{
			UnitySingleton<UIManager>.instance.ShowPanel("NewUI/AxieProfile", new AxieProfileView.ViewData
			{
				axieData = axieData
			}, null, null);
		}

		// Token: 0x04002AF2 RID: 10994
		private List<IBaseLauncher> launchers;

		// Token: 0x04002AF3 RID: 10995
		private static bool _checkUnquipAll;

		// Token: 0x04002AF4 RID: 10996
		public static bool checkDelegatingUnequipRC;
	}
}
